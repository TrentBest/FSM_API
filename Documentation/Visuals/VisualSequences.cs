using System.Globalization;
using TheSingularityWorkshop.Workshop.Gui;
using TheSingularityWorkshop.Workshop.Gui.Svg;

/// <summary>
/// Animated, explanatory storyboards for the FSM_API documentation.
/// The base SVG attributes describe the completed state; SMIL animates the
/// teaching sequence when the viewing environment supports it.
/// </summary>
public static class VisualSequences
{
    public static void WriteAll(string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        Write(destinationDirectory, "fsm-api-add-state.svg", BuildAddState().Build(), 1280, 720);
        Write(destinationDirectory, "fsm-api-state-transition.svg", BuildTransition().Build(), 1280, 720);
        Write(destinationDirectory, "fsm-api-process-rate.svg", BuildProcessRate().Build(), 1280, 720);
    }

    private static void Write(string destinationDirectory, string name, GuiNode scene, int width, int height)
    {
        var svg = new SvgGuiRenderer().Render(scene, width, height);
        File.WriteAllText(Path.Combine(destinationDirectory, name), svg);
        Console.WriteLine($"Generated {name}");
    }

    private static GuiBuilder Frame(string id, string title, string description)
    {
        var scene = GuiBuilder.Create("svg-scene", id)
            .Text(title)
            .Property("description", description);
        scene.Child("svg-rect", "background", n => n
            .Property("width", "100").Property("height", "56.25")
            .Property("fill", "#101d2b"));
        scene.Child("svg-text", "title", n => n.Text(title)
            .Property("x", "5").Property("y", "7")
            .Property("fill", "#eef6ff").Property("font-size", "3.2")
            .Property("font-weight", "700"));
        return scene;
    }

    private static GuiBuilder BuildAddState()
    {
        var scene = Frame("fsm-api-add-state",
            "Adding a state: preview becomes part of the definition",
            "S0 is already defined. A proposed S1 appears as a dashed ghost, moves into its final position, resolves into a solid state, and gains a transition edge. The completed state is the static fallback.");

        scene.Child("svg-rect", "machine", n => n
            .Property("x", "9").Property("y", "13").Property("width", "82").Property("height", "34")
            .Property("rx", "2").Property("fill", "#172b3c")
            .Property("stroke", "#426478").Property("stroke-width", "0.45"));
        scene.Child("svg-circle", "s0", n => n
            .Property("cx", "31").Property("cy", "29").Property("r", "7")
            .Property("fill", "#174b49").Property("stroke", "#7ee0bd").Property("stroke-width", "0.8"));
        scene.Child("svg-text", "s0-label", n => n.Text("S0")
            .Property("x", "28.5").Property("y", "30").Property("fill", "#ffffff")
            .Property("font-size", "3").Property("font-weight", "700"));
        scene.Child("svg-line", "new-edge", n => n
            .Property("x1", "38").Property("y1", "29").Property("x2", "62").Property("y2", "29")
            .Property("stroke", "#ffcf86").Property("stroke-width", "0.7")
            .Property("marker-end", "url(#arrowhead)"));
        scene.Child("svg-defs", "definitions", defs => defs
            .Child("svg-marker", "arrowhead", marker => marker
                .Property("refX", "5").Property("refY", "5").Property("markerWidth", "4")
                .Property("markerHeight", "4").Property("orient", "auto")
                .Child("svg-polygon", "arrowhead-shape", polygon => polygon
                    .Property("points", "0,0 10,5 0,10").Property("fill", "#ffcf86"))));
        scene.Child("svg-circle", "s1", n => n
            .Property("cx", "69").Property("cy", "29").Property("r", "7")
            .Property("fill", "#25385a").Property("stroke", "#a5a9f5")
            .Property("stroke-width", "0.8").Property("stroke-dasharray", "0 0")
            .Child("svg-animate", "resolve-outline", a => a
                .Property("attributeName", "stroke-dasharray")
                .Property("from", "7 4").Property("to", "0 0")
                .Property("dur", "1.2s").Property("begin", "0s").Property("fill", "freeze"))
            .Child("svg-animate", "resolve-opacity", a => a
                .Property("attributeName", "opacity").Property("from", "0.35").Property("to", "1")
                .Property("dur", "1.2s").Property("begin", "0s").Property("fill", "freeze"))
            .Child("svg-animate-transform", "settle-position", a => a
                .Property("attributeName", "transform").Property("type", "translate")
                .Property("from", "0 8").Property("to", "0 0")
                .Property("dur", "1.2s").Property("begin", "0s").Property("fill", "freeze")));
        scene.Child("svg-text", "s1-label", n => n.Text("S1")
            .Property("x", "66.5").Property("y", "30").Property("fill", "#ffffff")
            .Property("font-size", "3").Property("font-weight", "700"));
        scene.Child("svg-text", "sequence-caption", n => n.Text("Existing state retained  •  proposed state resolves  •  connection becomes part of the definition")
            .Property("x", "12").Property("y", "42").Property("fill", "#d6e7f4")
            .Property("font-size", "2.25"));
        scene.Child("svg-text", "fallback-note", n => n.Text("Static fallback: both states and their completed relationship remain visible.")
            .Property("x", "12").Property("y", "52").Property("fill", "#9fb5c7")
            .Property("font-size", "2.0"));
        return scene;
    }


    private static GuiBuilder BuildProcessRate()
    {
        var scene = Frame("fsm-api-process-rate",
            "processRate: one host clock, three scheduling policies",
            "The host advances the processing group. Rate -1 and rate 1 participate on every host update call, rate 0 is not automatically ticked, and rate 3 participates on every third call. The cadence is a call count, not a duration.");

        scene.Child("svg-line", "host-timeline", n => n
            .Property("x1", "14").Property("y1", "14")
            .Property("x2", "86").Property("y2", "14")
            .Property("stroke", "#9fb5c7").Property("stroke-width", "0.55"));

        scene.Child("svg-circle", "host-cursor", n => n
            .Property("cx", "14").Property("cy", "14").Property("r", "1.5")
            .Property("fill", "#ffcf86").Property("stroke", "#fff1ce").Property("stroke-width", "0.35")
            .Child("svg-animate", "host-cursor-motion", a => a
                .Property("attributeName", "cx").Property("values", "14;86")
                .Property("dur", "6s").Property("begin", "0s")
                .Property("repeatCount", "indefinite")));

        for (var tick = 0; tick < 6; tick++)
        {
            var x = 14 + tick * 14.4;
            var tickNumber = tick + 1;
            scene.Child("svg-line", $"host-tick-{tickNumber}", n => n
                .Property("x1", x.ToString("0.0", CultureInfo.InvariantCulture)).Property("y1", "12")
                .Property("x2", x.ToString("0.0", CultureInfo.InvariantCulture)).Property("y2", "17")
                .Property("stroke", "#d6e7f4").Property("stroke-width", "0.4"));
            scene.Child("svg-text", $"host-tick-label-{tickNumber}", n => n
                .Text($"T{tickNumber}").Property("x", (x - 1.2).ToString("0.0", CultureInfo.InvariantCulture))
                .Property("y", "21").Property("fill", "#9fb5c7").Property("font-size", "1.9"));

            scene.Child("svg-circle", $"every-call-{tickNumber}", n => n
                .Property("cx", x.ToString("0.0", CultureInfo.InvariantCulture)).Property("cy", "29").Property("r", "2.1")
                .Property("fill", "#174b49").Property("stroke", "#7ee0bd").Property("stroke-width", "0.5")
                .Child("svg-animate", $"every-call-pulse-{tickNumber}", a => a
                    .Property("attributeName", "opacity").Property("values", "0.35;1;0.35")
                    .Property("keyTimes", "0;0.05;1").Property("dur", "6s").Property("begin", $"{tick}s")
                    .Property("repeatCount", "indefinite")));

            if (tick == 2 || tick == 5)
            {
                scene.Child("svg-circle", $"every-third-{tickNumber}", n => n
                    .Property("cx", x.ToString("0.0", CultureInfo.InvariantCulture)).Property("cy", "47").Property("r", "2.1")
                    .Property("fill", "#493b2d").Property("stroke", "#ffcf86").Property("stroke-width", "0.6")
                    .Child("svg-animate", $"every-third-pulse-{tickNumber}", a => a
                        .Property("attributeName", "opacity").Property("values", "0.35;1;0.35")
                        .Property("dur", "6s").Property("begin", $"{tick}s")
                        .Property("repeatCount", "indefinite")));
            }
        }

        scene.Child("svg-text", "every-call-label", n => n.Text("-1 / 1  •  every host update call")
            .Property("x", "8").Property("y", "26").Property("fill", "#7ee0bd")
            .Property("font-size", "2.5").Property("font-weight", "700"));
        scene.Child("svg-text", "manual-label", n => n.Text("0  •  no automatic group tick")
            .Property("x", "8").Property("y", "38").Property("fill", "#9fb5c7")
            .Property("font-size", "2.5").Property("font-weight", "700"));
        scene.Child("svg-line", "manual-lane", n => n
            .Property("x1", "14").Property("y1", "40").Property("x2", "86").Property("y2", "40")
            .Property("stroke", "#536b7d").Property("stroke-width", "0.45")
            .Property("stroke-dasharray", "2 2"));
        scene.Child("svg-text", "every-third-label", n => n.Text("3  •  every third host update call")
            .Property("x", "8").Property("y", "44").Property("fill", "#ffcf86")
            .Property("font-size", "2.5").Property("font-weight", "700"));
        scene.Child("svg-text", "call-count-note", n => n.Text("N counts calls to Update(group), not milliseconds. If the host ticks once per frame, N = 3 means every third frame.")
            .Property("x", "8").Property("y", "55").Property("fill", "#eef6ff")
            .Property("font-size", "2.0"));
        return scene;
    }

    private static GuiBuilder BuildTransition()
    {
        var scene = Frame("fsm-api-state-transition",
            "Executing a transition: lifecycle order matters",
            "The active marker highlights S0, follows the accepted transition edge, and arrives at S1. Exit belongs to the state being left; destination Enter is shown as the next eligible update.");

        scene.Child("svg-circle", "s0", n => n
            .Property("cx", "27").Property("cy", "28").Property("r", "8")
            .Property("fill", "#174b49").Property("stroke", "#7ee0bd").Property("stroke-width", "0.8"));
        scene.Child("svg-text", "s0-label", n => n.Text("S0")
            .Property("x", "24.5").Property("y", "29").Property("fill", "#ffffff").Property("font-size", "3").Property("font-weight", "700"));
        scene.Child("svg-circle", "s1", n => n
            .Property("cx", "73").Property("cy", "28").Property("r", "8")
            .Property("fill", "#25385a").Property("stroke", "#a5a9f5").Property("stroke-width", "0.8"));
        scene.Child("svg-text", "s1-label", n => n.Text("S1")
            .Property("x", "70.5").Property("y", "29").Property("fill", "#ffffff").Property("font-size", "3").Property("font-weight", "700"));
        scene.Child("svg-line", "transition-edge", n => n
            .Property("x1", "35").Property("y1", "28").Property("x2", "65").Property("y2", "28")
            .Property("stroke", "#ffcf86").Property("stroke-width", "0.8"));
        scene.Child("svg-circle", "active-marker", n => n
            .Property("cx", "27").Property("cy", "28").Property("r", "2")
            .Property("fill", "#ffcf86").Property("stroke", "#fff1ce").Property("stroke-width", "0.35")
            .Child("svg-animate", "traverse-edge", a => a
                .Property("attributeName", "cx").Property("values", "27;73")
                .Property("keyTimes", "0;1").Property("dur", "3s")
                .Property("begin", "0s").Property("fill", "freeze")));
        scene.Child("svg-text", "exit-step", n => n.Text("1  EXIT S0")
            .Property("x", "15").Property("y", "43").Property("fill", "#ffcf86").Property("font-size", "2.5").Property("font-weight", "700"));
        scene.Child("svg-text", "identity-step", n => n.Text("2  Current-state identity changes")
            .Property("x", "39").Property("y", "43").Property("fill", "#d6e7f4").Property("font-size", "2.25"));
        scene.Child("svg-text", "enter-step", n => n.Text("3  ENTER S1 on the next eligible update")
            .Property("x", "15").Property("y", "50").Property("fill", "#7ee0bd").Property("font-size", "2.5").Property("font-weight", "700"));
        return scene;
    }
