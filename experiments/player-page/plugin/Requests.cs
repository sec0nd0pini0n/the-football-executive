using SI.Bindable;
using SI.Core;
using UnityEngine;

namespace TheFootballExecutive.PlayerPage;

/// <summary>The only place that asks FM for values.</summary>
internal sealed class Requests
{
    static readonly Later later = new();
    static Bindings? queue;
    readonly List<(Bindings.Key Key, Bindings.ValueChangedCallback Callback)> asked = new();
    readonly List<TypedValue> owned = new();
    readonly Bindings bindings;
    bool released;

    public Requests(Bindings bindings) => this.bindings = queue = bindings;

    /// <summary>A copy of ours: FM's own value may go away with its page.</summary>
    public TypedValue Copy(TypedValue v) { var c = TypedValue.CreateCopyFrom(v); owned.Add(c); return c; }

    /// <summary>Does something once FM's queue can no longer reach it.</summary>
    public static void WhenSafe(Action action) => later.Add(Time.frameCount, action);

    public void Ask(TypedValue person, string property, Action<TypedValue?> read)
    {
        if (!PageRule.IsPerson(person.DataType?.FullName)) throw new InvalidOperationException("not a plain person: not asked");
        Bindings.ValueChangedCallback callback = (Action<Bindings.Key, TypedValue>)((_, v) =>
        {
            if (!released) Plugin.Try("value " + property, () => Plugin.Steps.Do("value " + property, () => read(v == null || v.IsNull ? null : v)));
        });
        asked.Add((BindingUtils.Request(bindings, person, property, bindings, callback), callback));
        Plugin.Balance.Made("questions to FM");
    }

    public void Release()
    {
        if (released) return;
        released = true;
        later.Add(Time.frameCount, () =>
        {
            foreach (var (key, callback) in asked) { var k = key; try { bindings.Unbind(ref k, callback); Plugin.Balance.Gone("questions to FM"); } catch { } }
        });
        later.Add(Time.frameCount, () => { foreach (var v in owned) try { v.Dispose(); } catch { } });
    }

    public static void Tick()
    {
        if (later.Any) later.Tick(Time.frameCount, () => { try { return queue?.m_pendingOpen is { } open ? open.Count == 0 : null; } catch { return null; } });
    }
}
