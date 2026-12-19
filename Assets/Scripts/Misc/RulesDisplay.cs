using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MyBox;
public class RulesDisplay : MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    public Toggle toggle;

    public void AssignRule(Rule rule)
    {
        this.transform.localScale = Vector3.one;
        this.gameObject.SetActive(true);
        nameText.text = Translator.inst.Translate(rule.name);
        descriptionText.text = rule.MyText;
    }
}
