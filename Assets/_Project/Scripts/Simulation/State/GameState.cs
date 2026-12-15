using System;

namespace Tycoon.Simulation
{
    [Serializable]
    public class GameState
    {
        public int Day = 1;
        public CompanyState Company = new CompanyState();

        public static GameState CreateNew(string companyName, decimal startingCash)
        {
            var state = new GameState();
            state.Company.Name = companyName;
            state.Company.Cash = startingCash;
            return state;
        }
    }
}