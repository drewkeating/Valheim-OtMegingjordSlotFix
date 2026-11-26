using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace OtMegingjordSlotFix
{
    // OtMegingjord only adds its level 2+ carry bonus when the game's Humanoid.m_utilityItem is the belt.
    // With a second utility item worn (ExtraSlots), m_utilityItem can be the other item, so the bonus is
    // skipped. This patch makes OtMegingjord's check also accept a belt worn in any equipped slot.
    [BepInPlugin(PluginGuid, "OtMegingjord Slot Fix", "1.0.0")]
    [BepInDependency("tlisonbee.valheim.otmegingjord", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "scooby_drew902.valheim.otmegingjordslotfix";
        private const string BeltName = "$item_beltstrength";
        private Harmony _harmony;

        private void Awake()
        {
            var belt = AccessTools.TypeByName("OtMegingjord.Belt");
            var target = belt == null ? null : AccessTools.Method(belt, "IsBeltEffect");
            if (target == null)
            {
                Logger.LogWarning("OtMegingjord.Belt.IsBeltEffect not found (mod changed?). Slot fix not applied.");
                return;
            }
            _harmony = new Harmony(PluginGuid);
            _harmony.Patch(target, postfix: new HarmonyMethod(typeof(Plugin).GetMethod(nameof(Postfix), BindingFlags.Static | BindingFlags.NonPublic)));
            Logger.LogInfo("OtMegingjord Slot Fix 1.0.0 loaded.");
        }

        private void OnDestroy()
        {
            if (_harmony != null) _harmony.UnpatchSelf();
        }

        // Parameter names must match OtMegingjord's IsBeltEffect(StatusEffect effect, out ItemData wornBelt).
        private static void Postfix(StatusEffect effect, ref ItemDrop.ItemData wornBelt, ref bool __result)
        {
            if (__result) return;
            var stats = effect as SE_Stats;
            if (stats == null || stats.m_addMaxCarryWeight <= 0f) return;
            var humanoid = effect.m_character as Humanoid;
            if (humanoid == null) return;
            var inventory = humanoid.GetInventory();
            if (inventory == null) return;
            foreach (var item in inventory.GetEquippedItems())
            {
                if (item.m_shared.m_name == BeltName
                    && item.m_shared.m_equipStatusEffect != null
                    && item.m_shared.m_equipStatusEffect.NameHash() == effect.NameHash())
                {
                    wornBelt = item;
                    __result = true;
                    return;
                }
            }
        }
    }
}
