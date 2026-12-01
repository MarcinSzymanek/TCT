using Core.Abilities;
using Core.ObjectTemplates;
using UnityEngine;
using FMD;

namespace GridEngine.Core {
using System.Collections.Generic;
	
	public class Unit : MonoBehaviour, IUnitView
	{
		private bool init = false;
		private Pos2 position;
		
		[SerializeField]
		private Sprite sprite;
		public Sprite Sprite {get => sprite;}
		private Stats stats;
		private Equipment equipment;
		
		[SerializeField]
		private UnitFaction faction;
		public UnitFaction Faction {
			get => faction;
		}
		
		[SerializeField]
		private int initiative;
		public int Initiative {get => initiative;}
		
		[SerializeField]
		private int health;

		public int Health
		{
			get => health;
		}
		public int Hp
		{
			get => health;
		}
		
		[SerializeField]
		private new string name;
		public string Name {get => name;}

		private int baseAp;
		[SerializeField]
		private int ap;
		public int Ap {get => ap;}

		[FMD.IntInject]
		[SerializeField] private Movement movement;
		
		void Awake() {
			sprite = GetComponentInChildren<SpriteRenderer>().sprite;
			if (!init) Init();
		}

		void Init()
		{
			equipment = GetComponent<Equipment>();
			stats = GetComponent<Stats>();
			baseAp = ap;
			init = true;
		}
		
		//public event System.Action<Unit> OnInitativeChange;
		
		public Pos2 GetPosition() => position;
		/// <summary>
		/// Represents any unit: A creature or player controllable character or a trap
		/// </summary>
		void Start()
		{
			position = MovementSystem.Instance.ToCellPosition(transform.position);
			UnitMap.Instance.Register(this);
		}
		
		public Movement GetMovement() => movement;

		public void UpdatePosition(Pos2 position_) {
			position = position_;
			UnitMap.Instance.UpdatePosition(this);
		}

		public void ResetAp()
		{
			ap = baseAp;
		}

		public void UpdateAp(int ap)
		{
			int target = this.ap += ap;
			if (target < 0 || target > baseAp)
			{
				Debug.LogError($"Cannot update AP. Target: ${target}, baseAp: ${baseAp}");
			}

			ap = target;
		}

		public void CalculateAttack()
		{
			var equipAttack = equipment.GetAttackStats();
			var weapon = equipment.GetWeapon();
			var statsAttack = stats.GetMeleeAttack();
		}

		// TODO: populate ability list via equipment + class / whatnot
		public Ability[] GetUnitAbilities()
		{
			IWeapon iWeapon = equipment.GetWeapon();
			
			return iWeapon.Abilities.ToArray();
		}
	}
	
	public class UnitInitativeComparer : IComparer<Unit> {
		public int Compare(Unit left, Unit right) {
			int? nullResult = left.CompareNullable(right);
			if(nullResult.HasValue) return nullResult.Value;
			return(left.Initiative.CompareTo(right.Initiative));
		}
	}
	
	public static class CompareExtensions{
		public static int? CompareNullable<T>(this T? left, T? right) where T : class {
			if(left == null && right == null) return 0;
			if (left == null) return -1;
			if (right == null) return 1;
			return null;
		}
	}
	
	/// <summary>
	/// The faction a unit can belong to
	/// </summary>
	public enum UnitFaction {
		Player = 1 << 0,
		Monsters = 1 << 1
	}
}
