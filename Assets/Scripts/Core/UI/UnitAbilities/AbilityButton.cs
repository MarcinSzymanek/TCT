using Core.Abilities;
using GridEngine.Core.UI.Tooltips;
using GridEngine.UI.Tooltips;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI.UnitAbilities
{
    [RequireComponent(typeof(TooltipButton))]
    public class AbilityButton : MonoBehaviour
    {
        public Image contentImage;
        private Ability ability;
        private TooltipButton button;

        private void Awake()
        {
            button = GetComponent<TooltipButton>();
            button.onClick.AddListener(TriggerAbility);
        }
    
        public void Setup(Ability ability)
        {
            this.ability = ability;
            button.SetTooltipData(TooltipHelper.CreateTooltipData(ability));
        }

        private void TriggerAbility()
        {
            Debug.Log($"Ability {ability.Name} triggered via button");
        }

    }
}
