using System.Windows.Media;
using WindowsBootscreenSimulatorPlus.Simulators;

namespace WindowsBootscreenSimulatorPlus.Tests;

[TestClass]
public class BootscreenTemplateTests
{

    /// <summary>
    /// Ensures that values, which are hidden after creation are actually hidden when queried
    /// </summary>
    [TestMethod]
    public void CheckHiddenValues()
    {
        var tmp = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "TEST TEMPLATE");
        tmp.SetValue("HiddenInt", 1);
        tmp.SetValue("HiddenStr", "TEST");
        tmp.SetValue("HiddenChoice", new BootscreenTemplate.TemplateChoice() { SelectedIndex = 0, Values = [] });
        tmp.SetValue("HiddenData", new byte[10], false);
        tmp.SetValue("HiddenColor", Colors.Red);
        tmp.SetValue("HiddenFont", new BootscreenTemplate.TemplateFont() { FontFamily = "sans-serif", FontSize = 18 });
        tmp.SetValue("HiddenProgressor", [0, 1, 2, 3]);
        // check that the values are visible when adding them initially
        Assert.Contains("HiddenInt", tmp.GetAllIntKeys());
        Assert.Contains("HiddenStr", tmp.GetAllStringKeys());
        Assert.Contains("HiddenChoice", tmp.GetAllChoiceKeys());
        Assert.Contains("HiddenData", tmp.GetAllDataKeys());
        Assert.DoesNotContain("HiddenData", tmp.GetAllImageKeys()); // not added as image, therefore should not be visible here
        Assert.Contains("HiddenColor", tmp.GetAllColorKeys());
        Assert.Contains("HiddenFont", tmp.GetAllFontKeys());
        Assert.Contains("HiddenProgressor", tmp.GetAllProgressorKeys());
        // hide the values and make sure they are actually not visible anymore
        tmp.HideValue("HiddenInt");
        tmp.HideValue("HiddenStr");
        tmp.HideValue("HiddenChoice");
        tmp.HideValue("HiddenData");
        tmp.HideValue("HiddenColor");
        tmp.HideValue("HiddenFont");
        tmp.HideValue("HiddenProgressor");
        Assert.DoesNotContain("HiddenInt", tmp.GetAllIntKeys());
        Assert.DoesNotContain("HiddenStr", tmp.GetAllStringKeys());
        Assert.DoesNotContain("HiddenChoice", tmp.GetAllChoiceKeys());
        Assert.DoesNotContain("HiddenData", tmp.GetAllDataKeys());
        Assert.DoesNotContain("HiddenData", tmp.GetAllImageKeys());
        Assert.DoesNotContain("HiddenColor", tmp.GetAllColorKeys());
        Assert.DoesNotContain("HiddenFont", tmp.GetAllFontKeys());
        Assert.DoesNotContain("HiddenProgressor", tmp.GetAllProgressorKeys());
    }

    /// <summary>
    /// Ensures that when using the Name setter, the value gets written to Strings dictionary with the key "FriendlyName"
    /// </summary>
    [STATestMethod]
    public void NameSetterTest()
    {
        var tmp = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows3, "BAD TEST")
        {
            Name = "GOOD TEST"
        };
        Assert.AreEqual("GOOD TEST", tmp.Name);
        Assert.AreEqual(tmp.Name, tmp.GetStringValue("FriendlyName"));
    }
}
