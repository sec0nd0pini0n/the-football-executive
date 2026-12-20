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

    [Fact] public void What_could_not_be_given_back_is_kept_and_tried_again()
    {
        var a = new Item(); var cover = New();
        cover.Hide(new[] { a }); a.Broken = true;
        Assert.False(cover.Restore());
        Assert.True(cover.Active);
        a.Broken = false;
        Assert.True(cover.Restore());
        Assert.Equal(("flex", false), (a.Display, cover.Active));
    }

    [Fact] public void A_value_that_did_not_stick_counts_as_not_given_back()
    {
        var value = "flex"; var deaf = false;
        var cover = new Cover<object, string>(_ => value, (_, v) => { if (!deaf) value = v; }, "none");
        cover.Hide(new[] { new object() }); deaf = true;
        Assert.False(cover.Restore());
    }

    [Fact] public void Parts_of_a_page_the_game_threw_away_can_be_forgotten()
    {
        var a = new Item(); var cover = New();
        cover.Hide(new[] { a }); a.Broken = true; cover.Restore();
        cover.Forget();
        Assert.False(cover.Active);
    }

    [Fact] public void Fifty_openings_leave_the_page_as_it_was()
    {
        var items = new[] { new Item(), new Item { Display = "none" }, new Item { Display = "" } }; var cover = New();
        for (var i = 0; i < 50; i++) { cover.Hide(items); Assert.True(cover.Restore()); }
        Assert.Equal(new[] { "flex", "none", "" }, items.Select(i => i.Display));
    }

    [Fact] public void Restoring_with_nothing_hidden_is_fine() => Assert.True(New().Restore());
}

public class PageRuleTests
{
    [Fact] public void Our_view_stays_only_on_the_same_page_with_the_same_player()
    {
        Assert.True(PageRule.MayStay(attached: true, samePage: true, samePlayer: true, whole: true, busy: false));
        Assert.False(PageRule.MayStay(false, true, true, true, false));
        Assert.False(PageRule.MayStay(true, false, true, true, false));
        Assert.False(PageRule.MayStay(true, true, false, true, false));
        Assert.False(PageRule.MayStay(true, true, true, false, false));   // FM rebuilt the page under our view
        Assert.False(PageRule.MayStay(true, true, true, true, true));     // a new day is being worked out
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

public class NameTests
{
    /// <summary>Stands in for FM's own RemoveEmbeddedData. The real one can only run inside the game.</summary>
    static string Unwrap(string s) => System.Text.RegularExpressions.Regex.Replace(s, "\u0002[A-Za-z0-9+/=]*\u0003", "");
    static string Link(string name) => "\u0002BAAAACAx" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Click to view " + name)) + "\u0003" + name;

    [Theory]
    [InlineData("Ana Example")]
    [InlineData("José Ñandú-Çelik")]
    [InlineData("Łukasz Żółć")]
    [InlineData("Þór Guðmundsson")]
    [InlineData("N'Golo D’Example")]
    [InlineData("Søren Ødegård Jr.")]
    [InlineData("Дмитрий Пример")]
    [InlineData("山田 太郎")]
    [InlineData("손 예시")]
    [InlineData("محمد مثال")]
    [InlineData("Pelé")]
    public void The_name_is_taken_out_of_the_link(string name)
    {
        Assert.Equal(name, Names.Read(Link(name), Unwrap));
        Assert.Equal(name, Names.Read(name, Unwrap));   // a name without a link stays as it is
    }

    [Theory]
    [InlineData("<link=\"x\">Ana Example</link>", "Ana Example")]
    [InlineData("<b>Ana</b>  <color=#fff>Example</color>", "Ana Example")]
    [InlineData("Ana\u200b Example\ufeff", "Ana Example")]
    [InlineData(" Ana\nExample ", "Ana Example")]
    public void Marks_and_tags_are_removed(string raw, string name) => Assert.Equal(name, Names.Read(raw, Unwrap));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("<b></b>")]
    [InlineData("FM.UI.PersonReference")]
    [InlineData("SI.Core.Record")]
    [InlineData("12345")]
    [InlineData("\u0002broken")]
    [InlineData("BAAAACAxMTEBIgMgMDExHAAAAGRpdUfuZH4AZmVyZOLlAAFmdjFiAQMAWWNPTwEDAXRuaWg")]
    public void Anything_that_is_not_a_name_becomes_not_known(string? raw) => Assert.Equal(Shown.NotKnown, Names.Read(raw, Unwrap));

    [Fact] public void A_failing_or_silent_unwrap_never_shows_code()
    {
        Assert.Equal(Shown.NotKnown, Names.Read(Link("Ana Example"), _ => throw new InvalidOperationException()));
        Assert.Equal(Shown.NotKnown, Names.Read(Link("Ana Example"), s => s));
        Assert.Equal(Shown.NotKnown, Names.Read(Link("Ana Example"), _ => null));
    }

    [Fact] public void The_shape_tells_the_structure_without_the_text()
    {
        Assert.Equal("U+0002, 8 characters, U+0003, 11 characters", Names.Shape("\u0002BAAAACAx\u0003Ana Example"));
        Assert.Equal("nothing", Names.Shape(null));
    }
}

public class PortraitTests
{
    [Theory]
    [InlineData(1000, 260, 310)]
    [InlineData(500, 189, 225)]     // a low window gets a smaller frame in the same shape
    [InlineData(0, 260, 310)]       // not laid out yet
    [InlineData(float.NaN, 260, 310)]
    [InlineData(100, 101, 120)]     // never a stamp
    public void The_frame_follows_the_height_of_the_page(float page, float w, float h)
    {
        var f = Portrait.Frame(page);
        Assert.Equal((w, h), (MathF.Round(f.Width), MathF.Round(f.Height)));
    }

    [Theory]
    [InlineData(260, 310, 260, 310)]
    [InlineData(250, 250, 260, 260)]
    [InlineData(180, 180, 260, 260)]
    [InlineData(200, 400, 155, 310)]
    [InlineData(400, 200, 260, 130)]
    [InlineData(0, 10, 0, 0)]
    public void A_picture_of_any_shape_fits_whole_and_undistorted(float pw, float ph, float w, float h)
    {
        var d = Portrait.Fit(260, 310, pw, ph);
        Assert.Equal((w, h), (MathF.Round(d.Width), MathF.Round(d.Height)));
        Assert.True(d.Width <= 260.01f && d.Height <= 310.01f);
        if (pw > 0) Assert.Equal(pw / ph, d.Width / d.Height, 3);
    }
}

public class StepsTests
{
    double now; readonly List<string> lines = new();
    Steps New() => new(() => now, lines.Add);

    [Fact] public void A_slow_frame_names_its_steps_and_what_is_not_covered()
    {
        var s = New();
        s.Frame(() => { s.Do("find page", () => now += 2); s.Do("font", () => now += 480); now += 10; }, 7);
        Assert.Single(lines);
        Assert.Contains("frame 7", lines[0]); Assert.Contains("492", lines[0]);
        Assert.Contains("font 480", lines[0]); Assert.Contains("find page 2", lines[0]); Assert.Contains("outside the steps 10", lines[0]);
    }

    [Fact] public void Quick_frames_are_silent()
    {
        var s = New();
        for (var i = 0; i < 1000; i++) s.Frame(() => s.Do("look", () => now += 1), i);
        Assert.Empty(lines);
    }

    [Fact] public void A_slow_callback_outside_a_frame_is_named_too()
    {
        var s = New();
        s.Do("value Name", () => now += 30);
        Assert.Contains("value Name 30", Assert.Single(lines));
    }

    [Fact] public void The_log_can_not_be_flooded()
    {
        var s = New();
        for (var i = 0; i < 500; i++) s.Do("slow", () => now += 50);
        Assert.Equal(Steps.MaxLines, lines.Count);
        Assert.Contains("slow 500x, average 50.0, worst 50.0", s.Summary());
    }

    [Fact] public void A_step_inside_a_step_is_not_counted_twice()
    {
        var s = New();
        s.Frame(() => s.Do("show", () => { now += 5; s.Do("face", () => now += 20); }), 1);
        Assert.Contains("25.0 ms", lines[0]); Assert.Contains("show 5", lines[0]); Assert.Contains("face 20", lines[0]);
    }

    [Fact] public void A_failing_step_is_still_timed_and_the_error_goes_on()
    {
        var s = New();
        Assert.Throws<InvalidOperationException>(() => s.Do("bad", () => { now += 40; throw new InvalidOperationException(); }));
        Assert.Contains("bad 40", Assert.Single(lines));
        s.Do("next", () => now += 1);
        Assert.Contains("next 1x", s.Summary());
    }
}

public class TripTests
{
    [Fact] public void Says_only_what_was_seen()
    {
        Assert.Null(Trip.Verdict(seen: false, samePlayer: null, waited: 1));
        Assert.Equal("seen open, for the same player", Trip.Verdict(true, true, 0.3));
        Assert.Equal("seen open, but for ANOTHER player", Trip.Verdict(true, false, 0.3));
        Assert.Null(Trip.Verdict(true, null, 0.3));   // its player may still arrive
        Assert.Equal("seen open, its player could not be read", Trip.Verdict(true, null, Trip.Limit));
        Assert.Equal("NOT seen: not confirmed", Trip.Verdict(false, null, Trip.Limit));
    }
}
