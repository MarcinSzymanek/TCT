using System.Collections.Generic;
using Core.Abilities;
using GridEngine.Core;
using UnityEngine;

namespace Core.UI.UnitAbilities
{
    public class UnitAbilityPanel : MonoBehaviour
    {
        public List<Ability> abilities = new List<Ability>();

        public GameObject abilityButtonPrefab;
        public List<GameObject> abilityButtons = new List<GameObject>();

        void OnEnable()
        {
            PlayerUnitSelector.Instance.UnitSelectedEvent += OnUnitSelected;
            PlayerUnitSelector.Instance.UnitDeselectedEvent += OnUnitDeselected;
        }

        void OnDisable()
        {
            if (PlayerUnitSelector.Instance != null)
            {
                PlayerUnitSelector.Instance.UnitSelectedEvent -= OnUnitSelected;
                PlayerUnitSelector.Instance.UnitDeselectedEvent -= OnUnitDeselected;
            }
        }

        private void OnUnitSelected(Unit unit)
        {
            Debug.Log("Ability panel unit selected");
            abilities.Clear();
            var unitAbilities = unit.GetUnitAbilities();
            if (abilityButtons.Count < unitAbilities.Length)
            {
                abilityButtons.Add(Instantiate(abilityButtonPrefab, transform));
            }

            int i = 0;

            foreach (Ability ability in unitAbilities)
            {
                Debug.Log($"Adding ability: {ability.Name}");
                abilities.Add(ability);
                abilityButtons[i].GetComponent<AbilityButton>().Setup(ability);
            }

            if (abilityButtons.Count <= unitAbilities.Length) return;
            for (; i < unitAbilities.Length - 1; i++)
            {
                abilityButtons[i].SetActive(false);
            }
        }

        private void OnUnitDeselected()
        {
            abilities.Clear();
        }
    }
}
