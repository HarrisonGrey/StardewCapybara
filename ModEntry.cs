using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace Capybara
{
    internal sealed class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.DayStarted += OnDayStarted;
        }
        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            if (Game1.player.hasOrWillReceiveMail("HarrisonGrey.AutoPetFlag"))
                AutoPetAllAnimals();
        }
        private void AutoPetAllAnimals()
        {
           Farm farm = Game1.getFarm();
           foreach (FarmAnimal animal in farm.getAllFarmAnimals())
           { 
                animal.pet(Game1.player, is_auto_pet: true);
           }
        }
    }
}