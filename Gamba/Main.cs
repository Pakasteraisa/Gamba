using Godot;
using System;

public partial class Main : Node2D
{
	public uint rng = 1;
	public uint rngMod = 0;
	public uint moneyAmount = 10;
	public uint amountBet = 0;
	public uint slot1 = 1;			//1 = black
	public uint slot2 = 1;			//2 = red
	public uint slot3 = 1;			//3 = green

	public override void _Ready()
	{
		//
	}

	public override void _Process(double delta)
	{
		//
	}

	public void OnSlotButtonPressed()
	{
		for (int i = 1; i <= 3; ++i)
		{
			roll();
		}
	}

	public void roll()
	{
		rng = GD.Randi() % 37 + 1;		//[1,37]
		rngMod = rng % 2;				//Even or Odd

		if (rng == 37)
		{
			GD.Print("Green");
		}
		if (rngMod == 1 && rng != 37)
		{
			GD.Print("Black");
		}
		else
		{
			GD.Print("Red");
		}
	}

	public void OnPlusOneButtonPressed()
	{
		amountBet = amountBet + 1;
		BetAdded();
	}

	public void OnPlusTenButtonPressed()
	{
		amountBet = amountBet + 10;
		BetAdded();
	}

	public void BetAdded()
	{
		GD.Print("Total Bet Amount: " + amountBet);
	}
}
