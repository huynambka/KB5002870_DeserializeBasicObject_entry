using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Toolbar : ISolutionComponent, IBinarySerializable
{
	internal static readonly string[] ToolbarButtonActionNames = new string[16]
	{
		"submit", "save", "saveAs", "close", "view", "print", "refresh", "newItem", "editItem", "submitListItem",
		"listItemViews", "deleteItem", "alertMe", "closeListItem", "listDisplayDeleteItem", "listDisplayCloseItem"
	};

	private Solution _solution;

	private bool _enabledTop;

	private bool _enabledBottom;

	private List<ToolbarButton> _buttons;

	private bool _saveDisabled;

	private bool _printDisabled;

	private bool _submitDisabled;

	internal static Dictionary<string, ToolbarButtonAction> ToolbarButtonNameLookup = InitializeToolbarButtonNameLookup();

	internal bool Defined => _buttons.Count > 0;

	internal bool EnabledTop => _enabledTop;

	internal bool EnabledBottom => _enabledBottom;

	internal bool SaveDisabled => _saveDisabled;

	internal bool PrintDisabled => _printDisabled;

	internal bool SubmitDisabled => _submitDisabled;

	internal List<ToolbarButton> Buttons
	{
		get
		{
			if (Defined)
			{
				return _buttons;
			}
			return _buttons;
		}
	}

	internal Solution Solution => _solution;

	private static Dictionary<string, ToolbarButtonAction> InitializeToolbarButtonNameLookup()
	{
		Dictionary<string, ToolbarButtonAction> dictionary = new Dictionary<string, ToolbarButtonAction>(StringComparer.Ordinal);
		dictionary.Add("submit", ToolbarButtonAction.submit);
		dictionary.Add("save", ToolbarButtonAction.save);
		dictionary.Add("saveAs", ToolbarButtonAction.saveAs);
		dictionary.Add("close", ToolbarButtonAction.close);
		dictionary.Add("view", ToolbarButtonAction.view);
		dictionary.Add("print", ToolbarButtonAction.print);
		dictionary.Add("refresh", ToolbarButtonAction.refresh);
		return dictionary;
	}

	internal Toolbar(Solution solution)
	{
		_solution = solution;
		_buttons = new List<ToolbarButton>();
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		bool flag = false;
		bool isListItemForm = _solution.Information.IsListItemForm;
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:server/xsf2:toolbar", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string attribute = xPathNavigator.GetAttribute("enabledTop", string.Empty);
			string attribute2 = xPathNavigator.GetAttribute("enabledBottom", string.Empty);
			if (attribute == "yes")
			{
				_enabledTop = true;
			}
			else
			{
				_enabledTop = false;
			}
			if (attribute2 == "yes")
			{
				_enabledBottom = true;
			}
			else
			{
				_enabledBottom = false;
			}
			if (EnabledTop || EnabledBottom)
			{
				if (isListItemForm)
				{
					AddDefaultButtons(isListItemForm);
				}
				else
				{
					XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("xsf2:commands", solutionNamespaceManager);
					if (xPathNavigator2 != null && xPathNavigator2.HasChildren)
					{
						XPathNodeIterator xPathNodeIterator = xPathNavigator2.Select("xsf2:command", solutionNamespaceManager);
						while (xPathNodeIterator.MoveNext())
						{
							ToolbarButton toolbarButton = ToolbarButton.Parse(this, xPathNodeIterator.Current, documentClassNode, solutionNamespaceManager);
							if (toolbarButton != null)
							{
								_buttons.Add(toolbarButton);
								if (toolbarButton.Action == ToolbarButtonAction.save || toolbarButton.Action == ToolbarButtonAction.saveAs)
								{
									flag = true;
								}
							}
							else
							{
								Solution.ConverterLog.Add(ConverterLogId.XsfInvalidToolBarButton, ConverterLogLocation.Manifest(xPathNodeIterator.Current), xPathNodeIterator.Current.OuterXml);
							}
						}
					}
				}
			}
		}
		else
		{
			_enabledTop = true;
			_enabledBottom = !isListItemForm;
			flag = !isListItemForm;
			AddDefaultButtons(isListItemForm);
		}
		_buttons.Sort();
		if (Defined)
		{
			if (_enabledTop && _enabledBottom)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCHROMENUMTOOLBARSBOTH);
			}
			else if (_enabledTop)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCHROMENUMTOOLBARSTOP);
			}
			else
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSCHROMENUMTOOLBARSBOTTOM);
			}
		}
		XPathNavigator xPathNavigator3 = documentClassNode.SelectSingleNode("xsf:featureRestrictions/xsf:save/@ui", solutionNamespaceManager);
		if ((xPathNavigator3 != null && xPathNavigator3.Value == "disabled") || !flag)
		{
			_saveDisabled = true;
		}
		XPathNavigator xPathNavigator4 = documentClassNode.SelectSingleNode("xsf:featureRestrictions/xsf:print/@ui", solutionNamespaceManager);
		if (xPathNavigator4 != null && xPathNavigator4.Value == "disabled")
		{
			_printDisabled = true;
		}
		XPathNavigator xPathNavigator5 = documentClassNode.SelectSingleNode("xsf:submit", solutionNamespaceManager);
		if (xPathNavigator5 == null || _solution.DataAdapters.DisableSubmitMenuItem)
		{
			_submitDisabled = true;
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_enabledTop);
		writer.Write(_enabledBottom);
		writer.Write(_saveDisabled);
		writer.Write(_printDisabled);
		writer.Write(_submitDisabled);
		writer.WriteObjectList(_buttons);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_enabledTop = reader.ReadBoolean();
		_enabledBottom = reader.ReadBoolean();
		_saveDisabled = reader.ReadBoolean();
		_printDisabled = reader.ReadBoolean();
		_submitDisabled = reader.ReadBoolean();
		reader.ReadObjectList(_buttons, delegate(EnhancedBinaryReader innerReader, out ToolbarButton newObject)
		{
			newObject = ToolbarButton.Deserialize(this, reader);
		});
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	private void AddDefaultButtons(bool publishedToList)
	{
		if (publishedToList)
		{
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.submitListItem, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.listItemViews, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.closeListItem, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.alertMe, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.deleteItem, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.editItem, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.listDisplayDeleteItem, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.listDisplayCloseItem, this));
		}
		else
		{
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.submit, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.save, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.saveAs, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.close, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.view, this));
			_buttons.Add(ToolbarButton.Create(ToolbarButtonAction.print, this));
		}
	}
}
