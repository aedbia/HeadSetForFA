using FacialAnimation;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;
using Verse;


namespace HeadSetForFA
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatchHSA
    {
        static Type my = typeof(HarmonyPatchHSA);
        static HarmonyPatchHSA()
        {
            Harmony harmony = new Harmony("abfaa.headsetforfa");
            try
            {
                HarmonyMethod postfix = new HarmonyMethod(my.GetMethod(nameof(Postfix_GetTransform)));
                MethodInfo method0 = AccessTools.Method(typeof(PawnRenderNode), nameof(PawnRenderNode.GetTransform));
                if (method0 != null)
                {
                    harmony.Patch(method0, postfix: postfix);
                }
                Type fah = AccessTools.TypeByName("FacialAnimation.FAHelper");
                MethodInfo method1 = fah?.GetMethod("ShouldDrawPawn");
                if (method1 != null)
                {
                    harmony.Patch(method1, transpiler: new HarmonyMethod(my.GetMethod(nameof(Tran_ShouldDrawPawn))));
                }
            }
            catch (Exception e)
            {
                Log.Warning("HeadSetForFA ScaleFix Harmony Patching failed:" + e.Message);
            }
            try
            {
                MethodInfo method0 = AccessTools.Method(typeof(GraphicHelper), nameof(GraphicHelper.GetHeadOffset));
                if (method0 != null)
                {
                    harmony.Patch(method0, prefix: new HarmonyMethod(my.GetMethod(nameof(Prefix_GetHeadOffset))));
                }
            }
            catch (Exception e)
            {
                Log.Warning("HeadSetForFA SettingPatchOffset Harmony Patching failed");
            }
            try
            {
                MethodInfo method0 = AccessTools.Method(typeof(GraphicHelper), nameof(GraphicHelper.GetHeadMeshSet));
                if (method0 != null)
                {
                    harmony.Patch(method0, prefix: new HarmonyMethod(my.GetMethod(nameof(Prefix_GetHeadMeshSet))));
                }
            }
            catch (Exception e)
            {
                Log.Warning("HeadSetForFA SettingPatchScale Harmony Patching failed");
            }
            try
            {
                Type type = AccessTools.TypeByName("FacialAnimation.DrawFaceGraphicsComp");
                if (type != null)
                {
                    MethodInfo method0 = AccessTools.Method(type, "CheckEnableDrawing");
                    if (method0 != null)
                    {
                        harmony.Patch(method0, postfix: new HarmonyMethod(my.GetMethod(nameof(Postfix_CheckEnableDrawing))));
                    }
                }
            }
            catch (Exception e)
            {
                Log.Warning("HeadSetForFA SettingPatchDraw Harmony Patching failed");
            }
        }

        public static IEnumerable<CodeInstruction> Tran_ShouldDrawPawn(IEnumerable<CodeInstruction> codes, ILGenerator generator)
        {
            Label l1 = generator.DefineLabel();
            List<CodeInstruction> list = codes.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                var code = list[i];
                if (i == 42)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Callvirt, my.GetMethod(nameof(EnableSet)));
                    yield return new CodeInstruction(OpCodes.Ret);
                }
                else if (i > 42)
                {
                    continue;
                }
                else
                {
                    yield return code;
                }
            }
        }

        public static bool EnableSet(object obj, Pawn pawn)
        {

            HSMSetting.HSMData ageData = GetData(pawn);
            return ageData != null && ageData.CanDrawFA(pawn, true);
        }

        /*public static bool Prefix_ShouldDrawPawn(Pawn pawn, ref bool __result)
{
   __result = DrawPawn(pawn);
   return false;
}

private static bool DrawPawn(Pawn pawn)
{
   if (pawn == null)
   {
       return false;
   }
   Pawn_DrawTracker drawer = pawn.Drawer;
   bool flag;
   if (drawer == null)
   {
       flag = false;
   }
   else
   {
       PawnRenderer renderer = drawer.renderer;
       RotDrawMode? rotDrawMode = (renderer != null) ? new RotDrawMode?(renderer.CurRotDrawMode) : null;
       RotDrawMode rotDrawMode2 = RotDrawMode.Dessicated;
       flag = (rotDrawMode.GetValueOrDefault() == rotDrawMode2 & rotDrawMode != null);
   }
   if (flag)
   {
       return false;
   }

   return false;
}*/


        public static void Postfix_CheckEnableDrawing(Pawn pawn, ref bool __result)
        {
            if (pawn == null)
            {
                return;
            }
            if (__result)
            {
                __result = GetData(pawn).CanDrawXenoFA(pawn);
            }
        }


        public static bool Prefix_GetHeadMeshSet(Pawn pawn, ref Vector2 __result)
        {
            Vector2 vector2;
            HSMSetting.HSMData ageData = GetData(pawn);
            if (ageData == null)
            {
                return true;
            }
            if (!ageData.CanDrawFA(pawn, true, false))
            {
                vector2 = new Vector2(1.5f, 1.5f);
            }
            else
            {
                vector2 = ageData.Size;
            }
            __result = pawn.story.headType.narrow ? new Vector2((float)(vector2.x / 1.086995905648755), vector2.y) : vector2;
            return false;
        }

        public static bool Prefix_GetHeadOffset(Pawn pawn, ref List<Vector3> __result)
        {
            HSMSetting.HSMData ageData = GetData(pawn);

            if (ageData == null || !ageData.CanDrawFA(pawn, true))
            {
                return true;
            }
            List<Vector3> faceSet = new List<Vector3>
                    {
                        Vector3.zero,
                        Vector3.zero,
                        Vector3.zero,
                        Vector3.zero
                    };
            if (ageData.CanDrawFA(pawn, true))
            {
                faceSet[Rot4.North.AsInt] = new Vector3(ageData.OffsetNorth.x, 0, ageData.OffsetNorth.y);
                faceSet[Rot4.South.AsInt] = new Vector3(ageData.OffsetSouth.x, 0, ageData.OffsetSouth.y);
                faceSet[Rot4.East.AsInt] = new Vector3(ageData.OffsetEast.x, 0, ageData.OffsetEast.y);
                faceSet[Rot4.West.AsInt] = new Vector3(ageData.OffsetWest.x, 0, ageData.OffsetWest.y);
            }

            __result = faceSet;
            return false;
        }
        private static HSMSetting.HSMData GetData(Pawn pawn)
        {
            if (pawn == null && pawn.def == null)
            {
                return null;
            }
            if (HSMSetting.datas.TryGetValue(pawn.def.defName, out Dictionary<string, HSMSetting.HSMData> data))
            {
                if (pawn.def.race == null)
                {
                    return null;
                }
                if (pawn.def.race.lifeStageAges.NullOrEmpty())
                {
                    if (data.TryGetValue(SettingsUnit.noAge, out HSMSetting.HSMData ageData))
                    {
                        return ageData;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    if (data.TryGetValue(pawn.ageTracker.CurLifeStage.defName, out HSMSetting.HSMData ageData))
                    {
                        return ageData;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            else
            {
                return null;
            }
        }

        public static void Postfix_GetTransform(PawnDrawParms parms, ref Vector3 offset, ref Vector3 scale, PawnRenderNode __instance)
        {
            Pawn pawn = parms.pawn;
            PawnRenderNode node = __instance;
            bool a = node is PawnRenderNode_Hair || node is PawnRenderNode_Beard || node is PawnRenderNode_Tattoo_Head;
            bool b = node is PawnRenderNode_Apparel && node.Props.workerClass == typeof(PawnRenderNodeWorker_Apparel_Head);
            if (a || b)
            {
                HSMSetting.HSMData ageData = GetData(pawn);
                if (ageData != null && ageData.CanDrawFA(pawn, true))
                {
                    //scale = new Vector3(scale.x * ageData.Size.x * ageData.BaseSize.x / 1.5f, scale.y, scale.z * ageData.Size.y * ageData.BaseSize.y / 1.5f);
                    if (b)
                    {
                        scale.x *= ageData.Size.x * ageData.BaseSize.x / 1.5f; 
                        scale.z *= ageData.Size.y * ageData.BaseSize.y / 1.5f;
                    }
                    var offset0 = ageData.GetOffset(parms.facing.AsInt, true);
                    offset.x += offset0.x; 
                    offset.z += offset0.y;
                }
            }
        }

        /*public static IEnumerable<CodeInstruction> Transpiler_OffsetFor(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo patchinfo = AccessTools.Method(my, nameof(GetOffset));
            List<CodeInstruction> codes = instructions.ToList();
            for (int a = 0; a < codes.Count; a++)
            {
                CodeInstruction code = codes[a];
                if (a == 0)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_1);
                    yield return new CodeInstruction(OpCodes.Ldarg_2);
                    yield return new CodeInstruction(OpCodes.Call, patchinfo);
                }
                else
                {
                    yield return code;
                }
            }

        }

        public static Vector3 GetOffset(object node, PawnDrawParms parms)
        {

            if (node.Isnt<PawnRenderNode_Hair>() && node.Isnt<PawnRenderNode_Beard>() && node.Isnt<PawnRenderNode_Tattoo_Head>())
            {

                return Vector3.zero;
            }
            else
            {
                Vector3 offset = Vector3.zero;
                if (FacialAnimationMod.Settings.IgnoreHairMeshParams)
                {
                    List<Vector3> FAoffsets = GraphicHelper.GetHeadOffset(parms.pawn);
                    if (!FAoffsets.NullOrEmpty())
                    {
                        offset += FAoffsets[parms.facing.AsInt];
                    }
                }
                return offset;
            }
        }*/

        /*public static IEnumerable<CodeInstruction> TranPrefixRenderPawnInternal(IEnumerable<CodeInstruction> codeInstructions, ILGenerator generator)
        {
            Label l1 = generator.DefineLabel();
            Label l2 = generator.DefineLabel();
            List<CodeInstruction> codes = codeInstructions.ToList();
            for (int a = 0; a < codes.Count; a++)
            {
                CodeInstruction code = codes[a];

            }
        }*/
    }

}