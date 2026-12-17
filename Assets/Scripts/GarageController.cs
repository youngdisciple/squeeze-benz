using TMPro;
using UnityEngine;

public class GarageController : MonoBehaviour
{
    [SerializeField] TMP_Text walletText, messageText;
    [SerializeField] GarageCard cardPrefab;
    [SerializeField] RectTransform content;
    GarageCard[] cards;

    void Start()
    {
        int count = GameManager.Instance.CarCount;
        cards = new GarageCard[count];
        for (int i = 0; i < count; i++)
        {
            cards[i] = Instantiate(cardPrefab, content, false);
            cards[i].Bind(this, i);
        }
        Refresh();
    }

    void Update() { messageText.text = GameManager.Instance.Notice; }

    public void Buy(int i) { GameManager.Instance.BuyCar(i); Refresh(); }
    public void Select(int i) { GameManager.Instance.SelectCar(i); Refresh(); }
    public void Upgrade(int i) { GameManager.Instance.UpgradeCar(i); Refresh(); }

    void Refresh()
    {
        GameManager game = GameManager.Instance;
        walletText.text = $"Credits: {game.Wallet}";
        for (int i = 0; i < cards.Length; i++)
            cards[i].Refresh(game, i);
    }
}
