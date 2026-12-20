using TheFootballExecutive.PlayerPage;
using Xunit;

public class CoverTests
{
    sealed class Item { public string Display = "flex"; public bool Broken; }
    static Cover<Item, string> New() => new(i => i.Display, (i, v) => { if (i.Broken) throw new InvalidOperationException(); i.Display = v; }, "none");

    [Fact] public void Hides_and_gives_back_exactly_what_was_there()
    {
        var (a, b) = (new Item(), new Item { Display = "none" });
        var cover = New();
        cover.Hide(new[] { a, b });
        Assert.Equal(("none", "none"), (a.Display, b.Display));
        cover.Restore();
        Assert.Equal(("flex", "none"), (a.Display, b.Display));
        Assert.False(cover.Active);
    }

    [Fact] public void Hiding_twice_keeps_the_first_values()
    {
        var a = new Item(); var cover = New();
        cover.Hide(new[] { a }); cover.Hide(new[] { a }); cover.Restore();
        Assert.Equal("flex", a.Display);
    }

    [Fact] public void One_broken_item_does_not_keep_the_others_hidden()
    {
        var (a, b) = (new Item(), new Item()); var cover = New();
        cover.Hide(new[] { a, b });
        a.Broken = true;
        Assert.False(cover.Restore());
        Assert.Equal("flex", b.Display);
    }

    [Fact] public void A_failure_while_hiding_gives_everything_back()
    {
        var (a, b) = (new Item(), new Item { Broken = true }); var cover = New();
        Assert.Throws<InvalidOperationException>(() => cover.Hide(new[] { a, b }));
        Assert.Equal("flex", a.Display);
        Assert.False(cover.Active);
    }

    [Fact] public void Restoring_with_nothing_hidden_is_fine() => Assert.True(New().Restore());
}

public class PageRuleTests
{
    [Fact] public void Our_view_stays_only_on_the_same_page_with_the_same_player()
    {
        Assert.True(PageRule.MayStay(attached: true, samePage: true, samePlayer: true, busy: false));
        Assert.False(PageRule.MayStay(false, true, true, false));
        Assert.False(PageRule.MayStay(true, false, true, false));
        Assert.False(PageRule.MayStay(true, true, false, false));
        Assert.False(PageRule.MayStay(true, true, true, true));
    }

    [Theory]
    [InlineData("FM.UI.PersonReference", true)]
    [InlineData("FM.UI.PersonEditSessionReference", false)]
    [InlineData("FM.UI.ContractEditSession", false)]
    [InlineData("FM.UI.TeamReference", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Only_a_person_may_be_asked_for_values(string? type, bool allowed) => Assert.Equal(allowed, PageRule.IsPerson(type));
}

public class ShownTests
{
    [Theory]
    [InlineData("22", "22")]
    [InlineData("0", "0")]
    [InlineData(" 7 ", "7")]
    [InlineData("", Shown.NotKnown)]
    [InlineData(null, Shown.NotKnown)]
    [InlineData("-1", Shown.NotKnown)]
    [InlineData("SI.Core.Record", Shown.NotKnown)]
    public void A_count_is_shown_only_when_it_is_one(string? raw, string shown) => Assert.Equal(shown, Shown.Count(raw));

    [Theory]
    [InlineData("Ana Example", "Ana Example")]
    [InlineData("  ", Shown.NotKnown)]
    [InlineData(null, Shown.NotKnown)]
    [InlineData("FM.UI.PersonReference", Shown.NotKnown)]
    public void A_name_is_never_invented(string? raw, string shown) => Assert.Equal(shown, Shown.Name(raw));
}

public class LaterTests
{
    [Fact] public void Waits_until_the_games_queue_was_empty_and_two_more_frames()
    {
        var gone = 0; bool? empty = false; var later = new Later();
        later.Add(10, () => gone++);
        later.Tick(11, () => empty); later.Tick(50, () => empty);
        Assert.Equal(0, gone);
        empty = true;
        later.Tick(51, () => empty); later.Tick(52, () => empty);
        Assert.Equal(0, gone);
        later.Tick(53, () => empty);
        Assert.Equal(1, gone);
        Assert.False(later.Any);
    }

    [Fact] public void Waits_long_when_the_queue_cannot_be_read()
    {
        var gone = 0; var later = new Later();
        later.Add(0, () => gone++);
        later.Tick(Later.Blind - 1, () => null);
        later.Tick(Later.Blind + 1, () => null);
        Assert.Equal(0, gone);
        later.Tick(Later.Blind + 3, () => null);
        Assert.Equal(1, gone);
    }

    [Fact] public void A_failing_release_does_not_stop_the_next()
    {
        var gone = 0; var later = new Later();
        later.Add(0, () => throw new InvalidOperationException());
        later.Add(0, () => gone++);
        for (var f = 1; f < 10; f++) later.Tick(f, () => true);
        Assert.Equal(1, gone);
    }
}

public class TimesTests
{
    [Fact] public void Keeps_count_average_and_worst()
    {
        var t = new Times(); t.Add(1); t.Add(3);
        Assert.Equal((2, 2.0, 3.0), (t.Count, t.Average, t.Worst));
        Assert.Equal(0, new Times().Average);
    }
}
