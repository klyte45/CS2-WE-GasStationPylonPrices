using BridgeWE;
using System;
using System.Reflection;

namespace K45WE_GasStationPylonPrices.Psl
{
    public static class PslRegistration
    {
        public static void Register()
        {
            try
            {
                RegisterFormulas(typeof(Mod).Assembly);
            }
            catch (NotImplementedException)
            {
                Mod.log.Warn("PSL: UpdateGroupBridge not patched (Write Everywhere too old?); skipping formula group registration.");
            }
            catch (Exception ex)
            {
                Mod.log.Warn($"PSL: formula registration failed: {ex.Message}");
            }
        }

        private static void RegisterFormulas(Assembly assembly)
        {
            foreach (var type in assembly.GetTypes())
            {
                var cat = type.GetCustomAttribute<ModFormulaCategoryAttribute>();
                if (cat == null) continue;
                if (!WEUpdateGroupBridge.RegisterFormulaUtilityClass(type, cat.Category)) continue;

                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    var formula = method.GetCustomAttribute<ModFormulaAttribute>();
                    if (formula == null) continue;
                    WEUpdateGroupBridge.RegisterFormulaRequiredUpdateGroups(method, formula.RequiredUpdateGroups ?? Array.Empty<uint>());
                }
            }
        }
    }
}
