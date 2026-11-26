using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class EvolutionScreen : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] EvolutionController evolutionController;
        [SerializeField] TMPro.TextMeshProUGUI beforeText;
        [SerializeField] TMPro.TextMeshProUGUI afterText;
        public void Show(EvolutionSO next)
        {
            if (panel != null) panel.SetActive(true);
            if (beforeText != null && evolutionController != null && evolutionController.CurrentStage != null)
                beforeText.text = evolutionController.CurrentStage.stageName;
            if (afterText != null && next != null) afterText.text = next.stageName;
            Time.timeScale = 0f;
        }
        public void ChooseRoute(int routeIndex)
        {
            var route = (EvolutionRoute)routeIndex;
            evolutionController?.Evolve(route);
            if (panel != null) panel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
