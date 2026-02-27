using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal struct Account
    {
		private int accountId;
		private string accountHolder;
		private double balance;

		public double Balance
		{
			get { return balance; }
		}


		public string AccountHolder
		{
			get { return accountHolder; }
			set { accountHolder = value; }
		}


		public int AccountId
        {
			get { return accountId; }
			set { accountId = value; }
		}

		public Account(int  _AccountId, string _AccountHolder, double _Balance)
		{
			accountId = _AccountId;
			accountHolder = _AccountHolder;
			balance = _Balance;
		}

	}
}
