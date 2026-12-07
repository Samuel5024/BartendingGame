using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class CocktailShakerProgressBar : MonoBehaviour
{
    public float maximum;

    public float current;

    public Image mask;

    [SerializeField] private CocktailShaker cocktailShaker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateProgressBar();
    }

    void GetCurrentFill()
    {
        float fillAmount = maximum > 0f ? current / maximum : 0f;
        mask.fillAmount = Mathf.Clamp01(fillAmount);
    }

    void UpdateProgressBar()
    {
        if (cocktailShaker == null || mask == null)
        {
            return;
        }

        current = cocktailShaker.CurrentShakeScore;
        maximum = cocktailShaker.TargetShakeScore;
        GetCurrentFill();
    }
}
