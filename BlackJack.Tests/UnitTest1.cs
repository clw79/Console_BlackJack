using System.Collections.Generic;
using BlackJack;
using Xunit;

public class PointCalculationsTests
{
    // Helper: make a hand from point values (11 = Ace).
    private static List<CardModel> Hand(params int[] values)
    {
        var hand = new List<CardModel>();
        foreach (int v in values)
            hand.Add(new CardModel { PointValue = v, Suit = "Spades", Number = v.ToString() });
        return hand;
    }

    [Theory]
    [InlineData(new[] { 11, 6 }, true)]      // A,6 = soft 17
    [InlineData(new[] { 11, 2, 4 }, true)]   // order that used to fail
    [InlineData(new[] { 10, 7 }, false)]     // hard 17
    [InlineData(new[] { 11, 6, 2 }, false)]  // soft 19: stand
    public void IsSoft17_DetectsCorrectly(int[] values, bool expected)
    {
        var hand = Hand(values);
        int points = new PointCalculations().AdjustForAces(hand);
        Assert.Equal(expected, PointCalculations.IsSoft17(hand, points));
    }

    [Fact]
    public void AdjustForAces_TwoAcesOverTwentyOne_ConvertsBoth()
    {
        // A(11) + 10 + A(11) = 32 -> should be 12, not 22
        Assert.Equal(12, new PointCalculations().AdjustForAces(Hand(11, 10, 11)));
    }

    [Fact]
    public void AdjustForAces_BustWithNoAces_StaysBusted()
    {
        Assert.Equal(25, new PointCalculations().AdjustForAces(Hand(10, 10, 5)));
    }

    [Fact]
    public void AdjustForAces_PairOfAces_IsTwelve()
    {
        Assert.Equal(12, new PointCalculations().AdjustForAces(Hand(11, 11)));
    }
}