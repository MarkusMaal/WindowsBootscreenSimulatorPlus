namespace WindowsBootscreenSimulatorPlus.Tests;

[TestClass]
public class TemplateRegistryTests
{

    private readonly TemplateRegistry _templateRegistry = new();

    /// <summary>
    /// Clears the template registry and inserts a test item making sure that it is present and has the correct data
    /// </summary>
    [TestMethod]
    public void TemplateInsert()
    {
        _templateRegistry.AllTemplates.Clear();
        Assert.IsEmpty(_templateRegistry.AllTemplates);
        _templateRegistry.AllTemplates.Add(new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "TEST TEMPLATE"));
        Assert.AreEqual("TEST TEMPLATE", _templateRegistry.AllTemplates.First().Name);
        Assert.AreEqual(BootscreenTemplate.Simulator.WindowsMetro, _templateRegistry.AllTemplates.First().GetSimulatorType());
        Assert.HasCount(1, _templateRegistry.AllTemplates);
    }

    /// <summary>
    /// Makes sure that template registry is not empty and that removing an item changes the count
    /// </summary>
    [TestMethod]
    public void TemplateRemove()
    {
        Assert.IsGreaterThan(0, _templateRegistry.AllTemplates.Count);
        var initialCount = _templateRegistry.AllTemplates.Count;
        _templateRegistry.AllTemplates.RemoveAt(0);
        Assert.HasCount(initialCount - 1, _templateRegistry.AllTemplates);
    }

    /// <summary>
    /// Makes sure that calling TemplateRegistry.GetTemplates() returns all available templates as a string array
    /// </summary>
    [TestMethod]
    public void GetTemplateList()
    {
        List<string> expectedNames = [];
        foreach (var template in _templateRegistry.AllTemplates)
        {
            expectedNames.Add(template.Name);
        }
        var foundNames = _templateRegistry.GetTemplates();
        for (int i = 0; i < expectedNames.Count; i++)
        {
            Assert.AreEqual(foundNames[i], expectedNames[i]);
        }
    }

    /// <summary>
    /// Ensures that encoding the templates data into a JSON string and then decoding it results in the same data
    /// </summary>
    [TestMethod]
    public void TemplateRoundTrip()
    {
        var serialized = _templateRegistry.Serialize(false);
        var newRegistry = new TemplateRegistry();
        newRegistry.Deserialize(serialized);
        Assert.HasCount(newRegistry.AllTemplates.Count, _templateRegistry.AllTemplates);
        for (int i = 0; i < newRegistry.AllTemplates.Count; i++)
        {
            var newPreset = newRegistry.AllTemplates[i];
            var oldPreset = _templateRegistry.AllTemplates[i];
            Assert.HasCount(newPreset.GetAllBoolKeys().Length, oldPreset.GetAllBoolKeys());
            Assert.HasCount(newPreset.GetAllChoiceKeys().Length, newPreset.GetAllChoiceKeys());
            Assert.HasCount(newPreset.GetAllStringKeys().Length, newPreset.GetAllStringKeys());
            Assert.HasCount(newPreset.GetAllDataKeys().Length, newPreset.GetAllDataKeys());
            Assert.HasCount(newPreset.GetAllColorKeys().Length, newPreset.GetAllColorKeys());
            Assert.HasCount(newPreset.GetAllFontKeys().Length, newPreset.GetAllFontKeys());
            Assert.HasCount(newPreset.GetAllImageKeys().Length, newPreset.GetAllImageKeys());
            Assert.HasCount(newPreset.GetAllProgressorKeys().Length, newPreset.GetAllProgressorKeys());
            Assert.HasCount(newPreset.GetAllIntKeys().Length, newPreset.GetAllIntKeys());


            foreach (var b in oldPreset.GetAllBoolKeys()) Assert.AreEqual(oldPreset.GetBoolValue(b), newPreset.GetBoolValue(b));
            foreach (var c in oldPreset.GetAllChoiceKeys())
            {
                Assert.AreEqual(oldPreset.GetChoice(c)?.SelectedIndex, newPreset.GetChoice(c)?.SelectedIndex);
                Assert.AreEqual(oldPreset.GetChoice(c)?.SelectedValue, newPreset.GetChoice(c)?.SelectedValue);
                for (int j = 0; j < oldPreset.GetChoice(c)?.Values.Count; j++)
                {
                    Assert.AreEqual(oldPreset.GetChoice(c)?.Values[j], newPreset.GetChoice(c)?.Values[j]);
                }
            }

            foreach (var s in oldPreset.GetAllStringKeys())
            {
                Assert.AreEqual(oldPreset.GetStringValue(s), newPreset.GetStringValue(s));
            }

            foreach (var d in oldPreset.GetAllDataKeys())
            {
                for (int j = 0; j < oldPreset.GetDataValue(d).Length; j++)
                {
                    Assert.AreEqual(oldPreset.GetDataValue(d)[j], newPreset.GetDataValue(d)[j]);
                }
            }

            foreach (var c in oldPreset.GetAllColorKeys())
            {
                Assert.AreEqual(oldPreset.GetColorValue(c).A, newPreset.GetColorValue(c).A);
                Assert.AreEqual(oldPreset.GetColorValue(c).R, newPreset.GetColorValue(c).R);
                Assert.AreEqual(oldPreset.GetColorValue(c).G, newPreset.GetColorValue(c).G);
                Assert.AreEqual(oldPreset.GetColorValue(c).B, newPreset.GetColorValue(c).B);
            }

            foreach (var f in oldPreset.GetAllFontKeys())
            {
                Assert.AreEqual(oldPreset.GetFontValue(f)?.FontFamily, newPreset.GetFontValue(f)?.FontFamily);
                Assert.AreEqual(oldPreset.GetFontValue(f)?.FontSize, newPreset.GetFontValue(f)?.FontSize);
            }

            foreach (var p in oldPreset.GetAllProgressorKeys())
            {
                for (int j = 0; j < oldPreset.GetProgressorValue(p).Length; j++)
                {
                    Assert.AreEqual(oldPreset.GetProgressorValue(p)[j], newPreset.GetProgressorValue(p)[j]);
                }
            }

            foreach (var iv in oldPreset.GetAllIntKeys())
            {
                Assert.AreEqual(oldPreset.GetIntValue(iv), newPreset.GetIntValue(iv));
            }
        }
    }
}

