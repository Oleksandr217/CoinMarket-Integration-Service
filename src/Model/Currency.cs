using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace src.Model
{
    public class Currency : INotifyPropertyChanged
    {
        private string _name;
        private string _symbol;
        private decimal _price;
        private decimal _percent_change_24h;
        private int _cmc_rank;
        private decimal _market_cap;
        private double _market_cap_dominance;

        public string Name
        {
            get { return _name; }
            set 
            { 
                _name = value; 
                OnPropertyChanged();
            }

        }
        public string Symbol
        {
            get { return _symbol; }
            set 
            { 
                _symbol = value; 
                OnPropertyChanged();
            }
        }
        public decimal Price
        {
            get { return _price; }
            set
            {
                _price = value;
                OnPropertyChanged();
            }
        }
        public decimal Percent
        {
            get { return _percent_change_24h;}
            set
            {
                _percent_change_24h = value;
                OnPropertyChanged();
            }
        }
        public int CmcRank
        {
            get { return _cmc_rank; }
            set
            {
                _cmc_rank = value;
                OnPropertyChanged();
            }
        }
        public decimal MarketCap
        {
            get { return _market_cap; }
            set
            {
                _market_cap = value;
                OnPropertyChanged();
            }
        }
        public double MarketCapDominance
        {
            get { return _market_cap_dominance; }
            set 
            { 
                _market_cap_dominance = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
