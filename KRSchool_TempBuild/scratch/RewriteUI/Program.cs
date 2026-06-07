using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        string filePath = @"C:\Users\brisn\source\repos\KRSchool\KRSchool\Views\MainWindow.xaml";
        
        XDocument doc = XDocument.Load(filePath);
        XNamespace ns = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        
        var rootGrid = doc.Root.Elements(ns + "Grid").First();
        
        var colDefs = rootGrid.Element(ns + "Grid.ColumnDefinitions");
        if (colDefs != null) colDefs.Remove();
        
        var sidebarBorder = rootGrid.Elements(ns + "Border").FirstOrDefault(b => b.Attribute("Grid.Column")?.Value == "0");
        if (sidebarBorder != null) {
            sidebarBorder.Attribute("Grid.Column")?.Remove();
            sidebarBorder.SetAttributeValue("HorizontalAlignment", "Left");
            sidebarBorder.SetAttributeValue(ns + "Panel.ZIndex", "100");
            sidebarBorder.SetAttributeValue("ClipToBounds", "True");
            sidebarBorder.SetAttributeValue("Margin", "15,20,0,20");
            sidebarBorder.SetAttributeValue("Width", "70");
            
            var style = new XElement(ns + "Style", new XAttribute("TargetType", "Border"));
            var triggers = new XElement(ns + "Style.Triggers");
            
            var enterTrigger = new XElement(ns + "EventTrigger", new XAttribute("RoutedEvent", "MouseEnter"));
            var enterBegin = new XElement(ns + "BeginStoryboard");
            var enterStoryboard = new XElement(ns + "Storyboard");
            enterStoryboard.Add(new XElement(ns + "DoubleAnimation", 
                new XAttribute("Storyboard.TargetProperty", "Width"),
                new XAttribute("To", "260"),
                new XAttribute("Duration", "0:0:0.2")));
            enterBegin.Add(enterStoryboard);
            enterTrigger.Add(enterBegin);
            
            var leaveTrigger = new XElement(ns + "EventTrigger", new XAttribute("RoutedEvent", "MouseLeave"));
            var leaveBegin = new XElement(ns + "BeginStoryboard");
            var leaveStoryboard = new XElement(ns + "Storyboard");
            leaveStoryboard.Add(new XElement(ns + "DoubleAnimation", 
                new XAttribute("Storyboard.TargetProperty", "Width"),
                new XAttribute("To", "70"),
                new XAttribute("Duration", "0:0:0.2")));
            leaveBegin.Add(leaveStoryboard);
            leaveTrigger.Add(leaveBegin);
            
            triggers.Add(enterTrigger);
            triggers.Add(leaveTrigger);
            style.Add(triggers);
            
            sidebarBorder.Add(new XElement(ns + "Border.Style", style));
            
            var sv = sidebarBorder.Descendants(ns + "ScrollViewer").FirstOrDefault();
            if (sv != null)
                sv.SetAttributeValue("HorizontalScrollBarVisibility", "Hidden");
                
            var logoStack = sidebarBorder.Descendants(ns + "StackPanel").FirstOrDefault(s => s.Attribute("Orientation")?.Value == "Horizontal");
            if (logoStack != null)
                logoStack.SetAttributeValue("Margin", "15,0,0,20");
        }
        
        var mainContentGrid = rootGrid.Elements(ns + "Grid").FirstOrDefault(g => g.Attribute("Grid.Column")?.Value == "1");
        if (mainContentGrid != null)
        {
            mainContentGrid.Attribute("Grid.Column")?.Remove();
            mainContentGrid.SetAttributeValue("Margin", "90,0,0,0");
        }
        
        var resources = doc.Root.Element(ns + "Window.Resources");
        if (resources != null)
        {
            var btnStyle = resources.Elements(ns + "Style").FirstOrDefault(s => s.Attribute(x + "Key")?.Value == "SidebarButton");
            if (btnStyle != null)
            {
                var paddingSetter = btnStyle.Elements(ns + "Setter").FirstOrDefault(s => s.Attribute("Property")?.Value == "Padding");
                if (paddingSetter != null) paddingSetter.SetAttributeValue("Value", "15,0,0,0");
                
                var fontSizeSetter = btnStyle.Elements(ns + "Setter").FirstOrDefault(s => s.Attribute("Property")?.Value == "FontSize");
                if (fontSizeSetter != null) fontSizeSetter.SetAttributeValue("Value", "15");
            }
        }
        
        var buttons = doc.Descendants(ns + "Button").ToList();
        foreach(var btn in buttons) {
            var contentAttr = btn.Attribute("Content");
            if(contentAttr != null) {
                if(contentAttr.Value.Contains("⚙️")) {
                    contentAttr.Value = "\uE713";
                    btn.SetAttributeValue("FontFamily", "Segoe MDL2 Assets");
                    btn.SetAttributeValue("FontSize", "18");
                }
                if(contentAttr.Value.Contains("🎨")) {
                    contentAttr.Value = "\uE790";
                    btn.SetAttributeValue("FontFamily", "Segoe MDL2 Assets");
                    btn.SetAttributeValue("FontSize", "18");
                }
                if(contentAttr.Value.Contains("🔒")) {
                    contentAttr.Value = "\uE72E";
                    btn.SetAttributeValue("FontFamily", "Segoe MDL2 Assets");
                    btn.SetAttributeValue("FontSize", "18");
                }
                if(contentAttr.Value.Contains("🚪")) {
                    contentAttr.Value = "\uE8FB";
                    btn.SetAttributeValue("FontFamily", "Segoe MDL2 Assets");
                    btn.SetAttributeValue("FontSize", "18");
                }
            }
        }
        
        doc.Save(filePath);
        Console.WriteLine("Done!");
    }
}
