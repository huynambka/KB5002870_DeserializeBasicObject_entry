using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class CustomControlsState : IBinarySerializable
{
	private class CustomControlState
	{
		internal const string ControlPrefix = "_customcontrol";

		private string _controlId;

		private int _controlIndex;

		private int _snippetSerializationId;

		private string _viewName;

		private CustomControlData _controlData;

		private XPathNavigator _boundNode;

		private bool _registeredWebControl;

		private InfoPathSupportImpl _supportClass;

		internal int WebControlIndex => _controlIndex;

		internal string WebControlId
		{
			get
			{
				return _controlId;
			}
			set
			{
				_controlId = value;
			}
		}

		internal int SnippetSerializationId => _snippetSerializationId;

		internal string ViewName => _viewName;

		internal CustomControlData ControlData => _controlData;

		internal XPathNavigator Navigator => _boundNode;

		internal bool Deleted => _boundNode == null;

		internal bool RegisteredWebControl
		{
			get
			{
				return _registeredWebControl;
			}
			set
			{
				_registeredWebControl = value;
			}
		}

		internal bool InCurrentView => _controlData != null;

		internal InfoPathSupportImpl SupportClass
		{
			get
			{
				return _supportClass;
			}
			set
			{
				_supportClass = value;
			}
		}

		private CustomControlState()
		{
		}

		internal CustomControlState(XPathNavigator bindingNode, string controlId, int controlIndex, CustomControlData controlData)
		{
			_controlId = controlId;
			_controlData = controlData;
			_controlIndex = controlIndex;
			_snippetSerializationId = controlData.Snippet.SerializedId;
			_viewName = controlData.Snippet.View.Name;
			if (bindingNode != null)
			{
				SetNavigator(bindingNode, createMetadata: true);
			}
		}

		internal CustomControlState(string controlId, int controlIndex, int snippetSerializationId, string viewName)
		{
			_controlId = controlId;
			_controlIndex = controlIndex;
			_snippetSerializationId = snippetSerializationId;
			_viewName = viewName;
		}

		internal void MarkAsDeleted()
		{
			_boundNode = null;
		}

		internal void SetNavigator(XPathNavigator navigator, bool createMetadata)
		{
			if (_boundNode != null)
			{
				ULS.SendTraceTag(1831888498u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "We shouldn't ever set 2 navigators for the same CustomControl");
			}
			_boundNode = navigator.Clone();
			if (createMetadata && navigator is IInfoPathNodeMetadata infoPathNodeMetadata)
			{
				infoPathNodeMetadata.Metadata.CustomControlTokens.Add(_controlIndex);
			}
		}

		internal bool MapSnippetIdToControlData(CustomControls customControls)
		{
			foreach (CustomControlData customControl in customControls)
			{
				if (customControl.Snippet.SerializedId == _snippetSerializationId && customControl.Snippet.View.Name == _viewName)
				{
					_controlData = customControl;
					return true;
				}
			}
			return false;
		}
	}

	internal const int UnassignedControlIndex = -1;

	private const string AcceptAnyEmailAddressObjTag = "AcceptAnyEmailAddress";

	private const int SerializationVersion = 1;

	private Document _document;

	private List<CustomControlState> _controls;

	private CustomControlsState()
	{
	}

	internal CustomControlsState(Document document)
	{
		_document = document;
		_controls = new List<CustomControlState>();
	}

	internal CustomControlsState(EnhancedBinaryReader reader)
	{
		if (reader.VersionTable[VersionTableEntryId.CustomControlsState] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.CustomControlsState);
		}
		int num = reader.ReadInt32();
		_controls = new List<CustomControlState>(num);
		for (int i = 0; i < num; i++)
		{
			string controlId = reader.ReadStringOrNull();
			int controlIndex = reader.ReadInt32();
			int snippetSerializationId = reader.ReadInt32();
			string viewName = reader.ReadStringOrNull();
			_controls.Add(new CustomControlState(controlId, controlIndex, snippetSerializationId, viewName));
		}
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
		MapCustomControls();
	}

	internal void MapCustomControls()
	{
		if (_controls.Count <= 0)
		{
			return;
		}
		CustomControls customControlsCollection = _document.CurrentView.CustomControlsCollection;
		if (customControlsCollection.IsEmpty)
		{
			return;
		}
		foreach (CustomControlState control in _controls)
		{
			control.MapSnippetIdToControlData(customControlsCollection);
		}
		MapCustomControlsToNavigators();
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.CustomControlsState] = 1;
		writer.Write(_controls.Count);
		for (int i = 0; i < _controls.Count; i++)
		{
			writer.WriteStringOrNull(_controls[i].WebControlId);
			writer.Write(_controls[i].WebControlIndex);
			writer.Write(_controls[i].SnippetSerializationId);
			writer.WriteStringOrNull(_controls[i].ViewName);
		}
	}

	private CustomControlState Add(XPathNavigator bindingNode, string controlID, int controlIndex, CustomControlData controlData)
	{
		CustomControlState newControl = new CustomControlState(bindingNode, controlID, controlIndex, controlData);
		_controls.Add(newControl);
		_document.AfterFormIDLoadedCallback = delegate(string formId)
		{
			if (!newControl.WebControlId.StartsWith(formId, StringComparison.OrdinalIgnoreCase))
			{
				foreach (CustomControlState control in _controls)
				{
					if (control == newControl && !control.WebControlId.StartsWith(formId, StringComparison.OrdinalIgnoreCase))
					{
						control.WebControlId = formId + "_" + control.WebControlId;
					}
				}
			}
		};
		return newControl;
	}

	private void MapCustomControlsToNavigators()
	{
		XmlDocument mainXml = _document.MainXml;
		InfoPathXmlDocument.OrderedWalk(mainXml, InfoPathXmlDocument.Root.Skip, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Skip, delegate(int pos, XPathNavigator nav)
		{
			if (nav is IInfoPathNodeMetadata { Exists: not false } infoPathNodeMetadata && infoPathNodeMetadata.Metadata.HasCustomControlTokens)
			{
				foreach (int customControlToken in infoPathNodeMetadata.Metadata.CustomControlTokens)
				{
					foreach (CustomControlState control in _controls)
					{
						if (customControlToken == control.WebControlIndex)
						{
							control.SetNavigator(nav, createMetadata: false);
							break;
						}
					}
				}
			}
			return true;
		});
	}

	internal int GetCustomControlIndex(XPathNavigator navigator, SnippetElement snippet)
	{
		if (navigator is IInfoPathNodeMetadata { Exists: not false } infoPathNodeMetadata && infoPathNodeMetadata.Metadata.HasCustomControlTokens)
		{
			foreach (int customControlToken in infoPathNodeMetadata.Metadata.CustomControlTokens)
			{
				foreach (CustomControlState control in _controls)
				{
					if (control.InCurrentView && control.WebControlIndex == customControlToken && (control.ControlData.Snippet == snippet || snippet == null))
					{
						return customControlToken;
					}
				}
			}
		}
		return -1;
	}

	internal void DataBindCustomControls(Control parentControl)
	{
		bool flag = parentControl is XmlFormView xmlFormView && (xmlFormView.PrintWindow || xmlFormView.ListItemDisplayPage);
		foreach (CustomControlState control in _controls)
		{
			if (!control.Deleted && !control.RegisteredWebControl && control.InCurrentView && (!flag || !string.Equals(control.ControlData.Manifest.ControlName, "Person/Group Picker", StringComparison.OrdinalIgnoreCase)) && _document.CurrentView.CustomControlsCollection != null && !_document.CurrentView.CustomControlsCollection.IsEmpty)
			{
				RegisterWebControl(control);
			}
		}
	}

	internal void MarkCustomControlAsDeleted(XPathNavigator targetNode, CustomControlData controlData)
	{
		foreach (CustomControlState control in _controls)
		{
			if (!control.Deleted && control.ControlData == controlData && targetNode.IsSamePosition(control.Navigator))
			{
				control.MarkAsDeleted();
			}
		}
	}

	internal void RegisterNewCustomControl(XPathNavigator targetNode, CustomControlData controlData, XmlOperation operation)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		CustomControl customControl = controlData.Snippet.BaseControl as CustomControl;
		if (_document == null || customControl == null)
		{
			return;
		}
		CustomControlState customControlState = null;
		foreach (CustomControlState control in _controls)
		{
			if ((int)operation == 0 && !control.Deleted && control.ControlData == controlData && control.Navigator.IsSamePosition(targetNode))
			{
				customControlState = control;
				break;
			}
			if (control.Deleted && control.ControlData == controlData)
			{
				customControlState = control;
				customControlState.SetNavigator(targetNode, createMetadata: true);
				break;
			}
		}
		if (customControlState == null)
		{
			int count = _controls.Count;
			string controlID = "_customcontrol" + count;
			customControlState = _document.CustomControlsState.Add(targetNode, controlID, count, controlData);
		}
	}

	private static void UpdateAcceptAnyEmailAddress(CustomControlData controlData)
	{
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		if (!val.WebApplication.ExternalWorkflowParticipantsEnabled)
		{
			controlData.Snippet.BaseControl.ObjectTagDictionary.Remove("AcceptAnyEmailAddress");
			controlData.Snippet.BaseControl.ObjectTagDictionary.Add("AcceptAnyEmailAddress", "false");
		}
	}

	private void RegisterWebControl(CustomControlState controlState)
	{
		CustomControlData controlData = controlState.ControlData;
		CustomControl customControl = controlData.Snippet.BaseControl as CustomControl;
		CustomControlManifest manifest = controlData.Manifest;
		WebControl webControl = CustomControlsManifest.CreateControlByName(manifest.ControlName);
		PeopleEditor val = (PeopleEditor)(object)((webControl is PeopleEditor) ? webControl : null);
		if (val != null && HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null && HttpContext.Current.User.Identity.IsAuthenticated)
		{
			string value = null;
			if (controlData.Snippet.BaseControl.ObjectTagDictionary.TryGetValue("AcceptAnyEmailAddress", out value))
			{
				bool result = false;
				if (bool.TryParse(value, out result) && result)
				{
					UpdateAcceptAnyEmailAddress(controlData);
				}
			}
			val.HandleObjectTags(controlData.Snippet.BaseControl.ObjectTagDictionary);
			((EntityEditor)val).PreferContentEditableDiv = true;
		}
		if (!controlState.WebControlId.StartsWith(_document.HostInformation.FormID, StringComparison.OrdinalIgnoreCase))
		{
			controlState.WebControlId = _document.HostInformation.FormID + "_" + controlState.WebControlId;
			webControl.ID = controlState.WebControlId;
		}
		else
		{
			webControl.ID = controlState.WebControlId;
		}
		webControl.Enabled = !customControl.DisableEditing;
		webControl.Height = Unit.Parse(customControl.Height, CultureInfo.InvariantCulture);
		webControl.Width = Unit.Parse(customControl.Width, CultureInfo.InvariantCulture);
		InfoPathSupportImpl infoPathSupportImpl = CustomControlsManifest.CreateControlSupportClassByControlName(manifest.ControlName, webControl);
		string renderID = string.Concat(_document.HostInformation.FormID, "__", "databoundcontrol" + controlState.WebControlIndex);
		InfoPathDataBoundControl infoPathDataBoundControl = new InfoPathDataBoundControl(infoPathSupportImpl, renderID, isPostBack: false, _document, controlState.WebControlIndex, controlData.Snippet);
		infoPathDataBoundControl.BoundNode = controlState.Navigator;
		infoPathDataBoundControl.DataSourceName = "";
		infoPathDataBoundControl.DataSourceID = _document.DataSourceControlID;
		_document.DataBoundControlList.Add(infoPathDataBoundControl);
		controlState.RegisteredWebControl = true;
		controlState.SupportClass = infoPathSupportImpl;
	}

	internal void RebindWebControls(List<InfoPathDataBoundControl> dataBoundControls)
	{
		if (dataBoundControls == null)
		{
			return;
		}
		foreach (InfoPathDataBoundControl dataBoundControl in dataBoundControls)
		{
			int controlStateIndex = dataBoundControl.ControlStateIndex;
			dataBoundControl.BoundNode = _controls[controlStateIndex].Navigator;
			dataBoundControl.Document = _document;
			_controls[controlStateIndex].RegisteredWebControl = true;
		}
		_document.DataBoundControlList = dataBoundControls;
	}

	internal static void AddNewDataBoundControlsToPage(Control parentControl, Document document, bool readOnly)
	{
		document.CustomControlsState.DataBindCustomControls(parentControl);
		if (document.DataBoundControlList == null)
		{
			return;
		}
		foreach (InfoPathDataBoundControl dataBoundControl in document.DataBoundControlList)
		{
			if (parentControl.FindControl(dataBoundControl.ID) != null)
			{
				continue;
			}
			parentControl.Controls.Add(dataBoundControl);
			IInfoPathSupport infoPathSupportControl = dataBoundControl.InfoPathSupportControl;
			if (infoPathSupportControl is WebControl webControl && webControl.Controls[0] is WebControl webControl2)
			{
				webControl2.Style.Add("display", "none");
				webControl2.Enabled = webControl2.Enabled && !readOnly;
				PeopleEditor val = (PeopleEditor)(object)((webControl2 is PeopleEditor) ? webControl2 : null);
				if (val != null)
				{
					((EntityEditorWithPicker)val).PlaceButtonsUnderEntityEditor = false;
					((EntityEditorWithPicker)val).ShowButtons = webControl2.Enabled;
					((EntityEditor)val).Rows = 1;
					((EntityEditor)val).OnValueChangedClientScript = "CustomControl.OnValueChanged(\"" + webControl2.ClientID + "\");";
				}
			}
		}
	}

	internal void Render(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		foreach (CustomControlState control in _controls)
		{
			scriptWriter.WriteStartArray();
			scriptWriter.WriteValue(control.WebControlId);
			scriptWriter.WriteValue(control.InCurrentView ? control.ControlData.Manifest.InputName : string.Empty);
			scriptWriter.WriteValue("false");
			if (!(control.SupportClass is PeopleEditorIInfoPathSupportImpl peopleEditorIInfoPathSupportImpl))
			{
				scriptWriter.WriteValue(string.Empty);
			}
			else
			{
				scriptWriter.WriteValue(peopleEditorIInfoPathSupportImpl.ConvertEntitiesToXmlData());
			}
			scriptWriter.WriteEndArray();
		}
		scriptWriter.WriteEndArray();
	}
}
