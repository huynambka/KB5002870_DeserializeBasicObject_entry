using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:LevelHierarchyWebPart")]
public abstract class LevelHierarchyWebPart : CmsDataFormWebPart, INamingContainer
{
	private const int MaxHeaderTextLength = 500;

	private LevelHierarchyDataSource levelHierarchyDataSource;

	private int levelsToShow = 2;

	private string header = "";

	private string headerTemplate = "DefaultHeader";

	private int displayColumns = 3;

	private string level1Style = "Vertical";

	private string level2Style = "Vertical";

	private string level3Style = "Vertical";

	protected override string DefaultSampleData => string.Format(CultureInfo.InvariantCulture, "<Levels>\r\n                      <Level LevelNumber=\"1\" Path=\"/{0}1\" Title=\"{0} 1\" BeginColumn=\"true\" >\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}1\" Title=\"{1} 1\" />\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}2\" Title=\"{1} 2\" />\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}3\" Title=\"{1} 3\" />\r\n                      </Level>\r\n                      <Level LevelNumber=\"1\" Path=\"/{0}2\" Title=\"{0} 2\" BeginColumn=\"true\" >\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}1\" Title=\"{1} 1\" />\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}2\" Title=\"{1} 2\" />\r\n                        <Item LevelNumber=\"1\" Path=\"/{1}3\" Title=\"{1} 3\" />\r\n                      </Level>\r\n                    </Levels>", new object[2]
	{
		Resources.GetString("SlwpSampleDataSiteTitle"),
		Resources.GetString("SlwpSampleDataPageTitle")
	});

	private bool isEditMode
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			bool result = false;
			try
			{
				if (!((Control)(object)this).DesignMode && (int)ConsoleUtilities.GetContextualControlMode(((Control)(object)this).Page) == 2)
				{
					result = true;
				}
			}
			catch (HttpException)
			{
				result = false;
			}
			return result;
		}
	}

	protected virtual LevelHierarchyDataSource LevelHierarchyDataSource
	{
		get
		{
			if (levelHierarchyDataSource == null)
			{
				levelHierarchyDataSource = CreateDataSource();
			}
			return levelHierarchyDataSource;
		}
	}

	[Category("CategoryContent")]
	[DefaultValue(2)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int LevelsToShow
	{
		get
		{
			return levelsToShow;
		}
		set
		{
			levelsToShow = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Header
	{
		get
		{
			return header;
		}
		set
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			if (!string.IsNullOrEmpty(value) && value.Length > 500)
			{
				throw new WebPartPageUserException(Resources.GetFormattedString("ErrorInvalidTocHeaderLength", 500));
			}
			header = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue("DefaultHeader")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string HeaderTemplate
	{
		get
		{
			return headerTemplate;
		}
		set
		{
			headerTemplate = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue(3)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int DisplayColumns
	{
		get
		{
			return displayColumns;
		}
		set
		{
			if (value < 1)
			{
				displayColumns = 1;
			}
			else
			{
				displayColumns = value;
			}
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue("Vertical")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Level1Style
	{
		get
		{
			return level1Style;
		}
		set
		{
			level1Style = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue("Vertical")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Level2Style
	{
		get
		{
			return level2Style;
		}
		set
		{
			level2Style = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue("Vertical")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Level3Style
	{
		get
		{
			return level3Style;
		}
		set
		{
			level3Style = value;
		}
	}

	protected LevelHierarchyWebPart()
		: base("/Style Library/XSL Style Sheets/TableOfContentsMain.xsl", "/Style Library/XSL Style Sheets/Header.xsl", "/Style Library/XSL Style Sheets/LevelStyle.xsl")
	{
		ULS.Initialize();
		((DataFormWebPart)this).DataSourceID = "";
		((DataFormWebPart)this).DataSource = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ConfigureDataSource();
		((DataFormWebPart)this).ForceTransformRerun();
		((DataFormWebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected override bool ConnectToDataSourceControl()
	{
		return false;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.AddParameter("slw_iseditmode", string.Empty, (object)isEditMode);
		argList.RemoveParameter("slw_columnwidth", string.Empty);
		argList.AddParameter("slw_columnwidth", string.Empty, (object)(100 / DisplayColumns));
		string text = string.Format(CultureInfo.CurrentCulture, Resources.GetString("LHWebPartViewEmptyText"), new object[2]
		{
			"<a href=\"#\" onclick=\"" + ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode) + "\">",
			"</a>"
		});
		argList.AddParameter("slw_viewemptytext", string.Empty, (object)text);
		WebPartRuntime webPartRuntime = new WebPartRuntime();
		argList.AddExtensionObject("http://schemas.microsoft.com/WebPart/v3/Publishing/runtime", (object)webPartRuntime);
		base.ModifyXsltArgumentList(argList);
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		try
		{
			if (((Control)(object)this).DesignMode)
			{
				ConfigureDataSource();
				((DataFormWebPart)this).ForceTransformRerun();
			}
			if (((DataFormWebPart)this).DataSource is IHierarchicalDataSource hierarchicalDataSource)
			{
				return hierarchicalViewToXPathNavigator(hierarchicalDataSource.GetHierarchicalView(string.Empty));
			}
			return base.GetXPathNavigator(viewPath);
		}
		catch (Exception)
		{
			if (((Control)(object)this).DesignMode)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(((DataFormWebPart)this).SampleData)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				return xmlDocument.CreateNavigator();
			}
			throw;
		}
	}

	private static XPathNavigator hierarchicalViewToXPathNavigator(HierarchicalDataSourceView hierView)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.Indent = false;
		xmlWriterSettings.NewLineHandling = NewLineHandling.None;
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		xmlWriter.WriteStartElement("Levels");
		IHierarchicalEnumerable hierarchicalEnumerable = hierView.Select();
		IEnumerator enumerator = hierarchicalEnumerable.GetEnumerator();
		if (enumerator.MoveNext() && hierarchicalEnumerable.GetHierarchyData(enumerator.Current) is RootElementData rootElementData)
		{
			rootElementData.WriteAttributes(xmlWriter);
			IHierarchicalEnumerable children = rootElementData.GetChildren();
			recursiveCreateXmlHierarchyString(xmlWriter, children);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		xmlWriter.Close();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(stringBuilder.ToString());
		return xmlDocument.CreateNavigator();
	}

	private static void recursiveCreateXmlHierarchyString(XmlWriter writer, IHierarchicalEnumerable hierData)
	{
		IEnumerator enumerator = hierData.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LevelElementHierarchyData levelElementHierarchyData = (LevelElementHierarchyData)hierData.GetHierarchyData(enumerator.Current);
			writer.WriteStartElement(levelElementHierarchyData.HasChildren ? "Level" : "Item");
			levelElementHierarchyData.WriteAttributes(writer);
			if (levelElementHierarchyData.HasChildren)
			{
				recursiveCreateXmlHierarchyString(writer, levelElementHierarchyData.GetChildren());
			}
			writer.WriteEndElement();
		}
	}

	protected abstract LevelHierarchyDataSource CreateDataSource();

	protected void ConfigureDataSource()
	{
		LevelHierarchyDataSource levelHierarchyDataSource = LevelHierarchyDataSource;
		ConfigureDataSource(levelHierarchyDataSource);
		((DataFormWebPart)this).DataSourceID = levelHierarchyDataSource.ID;
		((DataFormWebPart)this).DataSource = levelHierarchyDataSource;
	}

	protected virtual void ConfigureDataSource(LevelHierarchyDataSource levelHierarchyDataSource)
	{
		levelHierarchyDataSource.NumLevels = LevelsToShow;
		levelHierarchyDataSource.NumColumns = DisplayColumns;
		levelHierarchyDataSource.Level1StyleTemplate = Level1Style;
		levelHierarchyDataSource.Level2StyleTemplate = Level2Style;
		levelHierarchyDataSource.Level3StyleTemplate = Level3Style;
		levelHierarchyDataSource.HeaderText = Header;
		levelHierarchyDataSource.HeaderTemplate = HeaderTemplate;
	}
}
