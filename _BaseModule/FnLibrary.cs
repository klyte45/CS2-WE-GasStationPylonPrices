using BridgeWE;
using Colossal.Entities;
using Game.Buildings;
using Game.Companies;
using K45WE_GasStationPylonPrices.Psl;
using Unity.Entities;

namespace K45WE_GasStationPylonPrices
{
    [ModFormulaCategory("K45::we_gspp.formulaCategory[fnLibrary]")]
    public static class FnLibrary
    {
        private readonly static EntityManager em = World.DefaultGameObjectInjectionWorld.EntityManager;

        [ModFormula(typeof(DynamicBuffer<TradeCost>), RequiredUpdateGroups = new uint[]
        {
            WeBuiltinUpdateGroups.BuildingMainRenter,
            WeBuiltinUpdateGroups.CompanyTradeCost,
        })]
        public static DynamicBuffer<TradeCost> GetSellingProducts(Entity src)
            => em.TryGetBuffer(src, true, out DynamicBuffer<Renter> renters)
            && renters.Length > 0
            && em.TryGetBuffer(renters[0].m_Renter, true, out DynamicBuffer<TradeCost> trades)
                ? trades
                : default;

        [ModFormula(typeof(string), RequiredUpdateGroups = new uint[]
        {
            WeBuiltinUpdateGroups.WeFormatCulture,
        })]
        public static string ToFormattedPrice(float price) => price <= 0 ? "-----" : WENumberFormattingFn.To4DigitsValue(price);
    }
}
