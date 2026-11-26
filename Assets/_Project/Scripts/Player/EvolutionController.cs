using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [RequireComponent(typeof(PlayerStats))]
    public class EvolutionController : MonoBehaviour
    {
        [SerializeField] EvolutionSO[] stages;
        [SerializeField] GameObject[] stageVisuals;
        PlayerStats stats;
        public EvolutionSO CurrentStage { get; private set; }
        public int CurrentStageIndex { get; private set; }
        void Awake()
        {
            stats = GetComponent<PlayerStats>();
            if (stages != null && stages.Length > 0) ApplyStage(0);
        }
        public bool CanEvolve()
        {
            var next = NextStage();
            if (next == null) return false;
            if (stats.Level < next.requiredLevel) return false;
            if (stats.Essence < next.requiredEssence) return false;
            return true;
        }
        public EvolutionSO NextStage()
        {
            if (stages == null) return null;
            int nextIndex = CurrentStageIndex + 1;
            return nextIndex < stages.Length ? stages[nextIndex] : null;
        }
        public void Evolve(EvolutionRoute route)
        {
            var next = NextStage();
            if (next == null) return;
            // Estagio 3 e uma bifurcacao: stages[] = [1, 2, 3a Guerreira, 3b Xama, 4].
            // Quem chama escolhe a rota; procuramos o estagio 3 com essa rota.
            if (CurrentStageIndex == 1 && next.stage == 3)
            {
                foreach (var s in stages)
                    if (s.stage == 3 && s.route == route)
                    {
                        if (s.requiredEssence > 0 && !stats.TrySpendEssence(s.requiredEssence)) return;
                        ApplyStage(System.Array.IndexOf(stages, s)); return;
                    }
                return;
            }
            if (next.requiredEssence > 0 && !stats.TrySpendEssence(next.requiredEssence)) return;
            ApplyStage(CurrentStageIndex + 1);
        }
        void ApplyStage(int index)
        {
            CurrentStageIndex = index;
            CurrentStage = stages[index];
            stats.ApplyEvolution(CurrentStage);
            for (int i = 0; i < stageVisuals.Length; i++)
                if (stageVisuals[i] != null) stageVisuals[i].SetActive(i == index);
            EventBus.RaiseEvolved(CurrentStage);
        }
    }
}
