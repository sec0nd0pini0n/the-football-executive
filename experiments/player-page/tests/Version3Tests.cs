using TheFootballExecutive.PlayerPage;
using Xunit;

public class Version3Tests
{
    [Theory]
    [InlineData("1", "1")]
    [InlineData(" 41 ", "41")]
    [InlineData("99", "99")]
    [InlineData("0", "not known")]
    [InlineData("-1", "not known")]
    [InlineData("255", "not known")]
    [InlineData("", "not known")]
    [InlineData(null, "not known")]
    [InlineData("ten", "not known")]
    public void A_shirt_number_is_1_to_99_or_not_known(string? raw, string shown) => Assert.Equal(shown, Shown.Shirt(raw));

    [Fact]
    public void The_view_stays_on_for_the_next_player_until_the_user_closes_it()
    {
        var f = new Following();
        Assert.False(f.On);
        f.Opened();
        f.Left(byUser: false, broken: false, now: 10);
        Assert.True(f.On);
        f.Opened();
        f.Left(byUser: true, broken: false, now: 11);
        Assert.False(f.On);
    }

    [Fact]
    public void After_an_error_it_does_not_come_back_by_itself()
    {
        var f = new Following();
        f.Opened();
        f.Left(byUser: false, broken: true, now: 1);
        Assert.False(f.On);
    }

    [Fact]
    public void It_looks_closely_only_shortly_after_a_player_was_left()
    {
        var f = new Following();
        f.Opened();
        f.Left(false, false, 10);
        Assert.Equal(Following.Close, f.Every(10.5f));
        Assert.Equal(Following.Rest, f.Every(10 + Following.CloseFor + .1f));
        f.Left(true, false, 20);
        Assert.Equal(Following.Rest, f.Every(20.1f));
    }

    [Fact]
    public void A_page_that_never_settles_is_left_to_FM()
    {
        var f = new Following();
        for (var i = 0; i < Following.MaxUnsettled; i++)
        {
            Assert.True(i == 0 || f.On);
            f.Opened();
            f.Unsettled();
            f.Left(false, false, i * .1f);
        }
        Assert.False(f.On);
        f.Opened(); f.Settled(); f.Left(false, false, 5);
        Assert.True(f.On);
    }

    [Theory]
    [InlineData(false, false, .5f, PortraitState.Waiting)]
    [InlineData(true, false, .5f, PortraitState.Shown)]
    [InlineData(false, false, 2f, PortraitState.None)]
    [InlineData(true, false, 9f, PortraitState.Shown)]      // a late picture takes the place of the notice
    [InlineData(false, true, 0f, PortraitState.None)]       // the layout itself is missing: no need to wait
    public void A_missing_portrait_becomes_a_notice_and_a_late_one_replaces_it(bool seen, bool noLayout, float waited, PortraitState state) =>
        Assert.Equal(state, Portrait.State(seen, noLayout, waited));

    [Fact]
    public void The_notice_is_shown_soon_but_not_at_once() => Assert.InRange(Portrait.Patience, 1f, 3f);

    [Fact]
    public void First_and_later_openings_are_counted_apart()
    {
        var o = new Openings();
        Assert.Equal("none yet", o.Text());
        o.Add(40); o.Add(4); o.Add(6);
        Assert.Equal("first 40.0 ms; 2 later ones: average 5.0, worst 6.0 ms", o.Text());
    }

    [Fact]
    public void What_was_made_and_not_let_go_is_counted()
    {
        var b = new Balance();
        b.Made("views"); b.Made("views"); b.Gone("views"); b.Made("clicks"); b.Gone("clicks");
        Assert.Equal(1, b.Open("views"));
        Assert.Equal(0, b.Open("clicks"));
        Assert.Equal("clicks 0 of 1, views 1 of 2", b.Text());
    }

    [Fact]
    public void A_report_is_written_once_when_everything_came_or_at_the_end()
    {
        var r = new Report("name", "shirt");
        Assert.False(r.Got("name", "A", 5));
        Assert.True(r.Got("shirt", "10", 7));
        Assert.False(r.Got("shirt", "10", 9));   // FM may send a value again
        Assert.Equal("name 'A' 5 ms, shirt '10' 7 ms", r.Text());
        var half = new Report("name", "shirt");
        half.Got("name", "B", 1);
        Assert.Equal("name 'B' 1 ms, shirt no answer", half.Text());
    }
}
