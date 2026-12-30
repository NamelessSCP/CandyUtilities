using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using InventorySystem.Items.Usables.Scp330;

namespace CandyUtilities;

[HarmonyPatch]
internal static class CandyWeightPatch
{
    private static bool Prepare()
    {
        // prevent patch if none match
        // harmony throws if TargetMethods returns empty
        return CandyUtil.Instance.Config.CandyWeightAdjustments != null && Scp330Candies.Candies.Any(candy => CandyUtil.Instance.Config.CandyWeightAdjustments.ContainsKey(candy.Kind));
    }
    
    private static IEnumerable<MethodBase> TargetMethods()
    {
        IEnumerable<ICandy> candies = Scp330Candies.Candies.Where(candy => CandyUtil.Instance.Config.CandyWeightAdjustments.ContainsKey(candy.Kind));
        // Logger.Debug(string.Join("\n", candies.Select(candy => candy.GetType().FullName)));
        return candies.Select(candy => candy.GetType().GetProperty(nameof(ICandy.SpawnChanceWeight))?.GetGetMethod() ?? throw new NullReferenceException($"Could not find SpawnChanceWeight on {candy.Kind}"));
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        // TODO: convert to CodeMatcher
        for (int i = 0; i < instructions.Count(); i++)
        {
            if (instructions.ElementAt(i).opcode == OpCodes.Ldfld)
            {
                yield return CodeInstruction.Call(typeof(CandyWeightPatch), nameof(GetWeight));
                continue;
            }
            
            yield return instructions.ElementAt(i);
        }
    }

    private static float GetWeight(ICandy candy) => CandyUtil.Instance.Config.CandyWeightAdjustments[candy.Kind];
}
/*
    IL_0000: ldarg.0      // this
    IL_0001: ldfld        float32 InventorySystem.Items.Usables.Scp330.CandyBlue::'<SpawnChanceWeight>k__BackingField'
    IL_0006: ret
*/
