namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "SN9", "Uzi", "P17", "CarbineSpecial" };
        int[] itemQuantities = { 2, 2, 5, 4 };
        int[] itemValues = { 590, 845, 345, 1100 };

        int totalQuantity = 0;
        int totalValue = 0;
        int mostExpensiveIndex = 0;

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine($"{itemNames[i]} : {itemQuantities[i]} Price : {itemValues[i]} pièces d'or");

            totalQuantity += itemQuantities[i];

            totalValue += itemQuantities[i] * itemValues[i];

            if (itemValues[i] > itemValues[mostExpensiveIndex])
            {
                mostExpensiveIndex = i;
            }
        }

        Console.WriteLine($"Nombre total d'objets : {totalQuantity}");
        Console.WriteLine($"Valeur totale : {totalValue} pièces d'or");
        Console.WriteLine($"Objet le plus cher : {itemNames[mostExpensiveIndex]}");
    }
}