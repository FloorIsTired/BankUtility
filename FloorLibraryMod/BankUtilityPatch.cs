using System;

public static class BankUtilityPatch
{
    public static void AccessBankInventory()
    {
        try
        {
            LayerInventory.CreateContainer(EClass.game.cards.container_deposit);
        }
        catch (Exception ex)
        {
            BankUtility.Log($"Error opening bank container: {ex.Message}\n{ex.StackTrace}");
        }
    }
}