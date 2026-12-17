using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GarageCard : MonoBehaviour
{
    [SerializeField] TMP_Text summary;
    [SerializeField] Button buy, select, upgrade;

    public void Bind(GarageController garage, int index)
    {
        buy.onClick.AddListener(() => garage.Buy(index));
        select.onClick.AddListener(() => garage.Select(index));
        upgrade.onClick.AddListener(() => garage.Upgrade(index));
    }

    public void Refresh(GameManager game, int index)
    {
        CarProfile car = game.GetCar(index);
        string status = game.SelectedCar == index ? "SELECTED" :
            game.Owns(index) ? "OWNED" :
            game.CanBuy(index) ? "AFFORDABLE" : "LOCKED";
        summary.text = $"{car.name} / {car.price} credits / {status}\n" +
            $"Speed {car.speed} Acceleration {car.acceleration} " +
            $"Handling {car.handling}\n" +
            $"Braking {car.braking} Traction {car.traction}" +
            (game.HasUpgrade(index) ? " Acceleration +20%" : "");
        buy.interactable = game.CanBuy(index);
        select.interactable = game.Owns(index) && game.SelectedCar != index;
        upgrade.interactable = game.CanUpgrade(index);
    }
}
