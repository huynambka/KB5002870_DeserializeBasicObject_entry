using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class SnippetElement : IBinarySerializable
{
	private enum FormattingTypes
	{
		None,
		DateTime,
		Number
	}

	internal const string VirtualCollectionChildXPath = ".";

	protected string _id;

	protected string _ctrlId;

	protected int _serializedId;

	protected SnippetEntryType _type;

	protected List<SnippetElement> _childSnippetElements;

	private ParsedXPath _bindingXPath;

	private ParsedXPath _itemBindingXPath;

	protected XmlToEdit[] _xmlToEdit;

	private FormattingInfo _formatingInfo;

	protected SnippetElement _parent;

	protected int _siblingIndex;

	protected int _multipleBindingClass;

	protected bool _isMultipleBoundCollectionDescendant;

	protected PostbackReason _postbackReason;

	protected SchemaNavigator _schemaType;

	private DataActions _dataActions;

	private RoundTripModel _roundTripModel;

	private RuntimeRoundTripModel _runtimeRoundTripModel;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.View _view;

	private BaseControl _baseControl;

	private bool _isControlIdAdded;

	internal List<SnippetElement> ChildSnippetElements => _childSnippetElements;

	internal BaseControl BaseControl
	{
		get
		{
			return _baseControl;
		}
		set
		{
			_baseControl = value;
		}
	}

	internal XmlToEdit[] XmlToEdit
	{
		get
		{
			return _xmlToEdit;
		}
		set
		{
			_xmlToEdit = value;
		}
	}

	internal SnippetEntryType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	internal string CtrlId
	{
		get
		{
			return _ctrlId;
		}
		set
		{
			_ctrlId = value;
		}
	}

	internal bool IsBoundToAuxDom
	{
		get
		{
			if (SchemaType != null)
			{
				return SchemaType.DomName.Length > 0;
			}
			return false;
		}
	}

	internal ParsedXPath BindingXPath => _bindingXPath;

	internal ParsedXPath ItemBindingXPath => _itemBindingXPath;

	internal int SerializedId
	{
		get
		{
			return _serializedId;
		}
		set
		{
			_serializedId = value;
		}
	}

	internal SnippetElement Parent
	{
		get
		{
			return _parent;
		}
		set
		{
			_parent = value;
			if (value != null)
			{
				IsMultipleBoundCollectionDescendant = _parent.IsMultipleBoundCollectionDescendant || _parent.MultipleBindingClass != -1;
			}
		}
	}

	internal int MultipleBindingClass
	{
		get
		{
			return _multipleBindingClass;
		}
		set
		{
			_multipleBindingClass = value;
			if (value != -1)
			{
				MarkMultipleBoundCollectionDescendants();
			}
		}
	}

	internal bool IsMultipleBoundCollectionDescendant
	{
		get
		{
			return _isMultipleBoundCollectionDescendant;
		}
		set
		{
			_isMultipleBoundCollectionDescendant = value;
			if (value)
			{
				MarkMultipleBoundCollectionDescendants();
			}
		}
	}

	internal PostbackReason PostbackReason => _postbackReason;

	internal DataActions DataActions => _dataActions;

	internal int SiblingIndex
	{
		get
		{
			return _siblingIndex;
		}
		set
		{
			_siblingIndex = value;
		}
	}

	internal SchemaNavigator SchemaType
	{
		get
		{
			return _schemaType;
		}
		set
		{
			_schemaType = (SchemaNavigator)value.Clone();
			if (_baseControl == null)
			{
				return;
			}
			if (!IsBoundToAuxDom && Type != SnippetEntryType.Unbindable && Type != SnippetEntryType.Invalid && _schemaType != null)
			{
				try
				{
					_baseControl.EffectiveXmlSchemaDatatype = _schemaType.ParseEffectiveDatatype(_baseControl.AllowBindingToStructuralTypes);
				}
				catch (InfoPathEffectiveXmlSchemaTypeException ex)
				{
					ULS.SendTraceTag(1819949416u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "EffectiveXmlSchemaType exception: {0}", ex.InnerArgumentException.ToString());
					_view.ViewControl.Solution.ConverterLog.Add(ConverterLogId.BindingInappropriateDatatype, ConverterLogLocation.Create(_baseControl));
				}
			}
			else
			{
				_baseControl.EffectiveXmlSchemaDatatype = null;
			}
			if (_baseControl.EffectiveXmlSchemaDatatype != null)
			{
				_baseControl.Datatypepersisted = _baseControl.EffectiveXmlSchemaDatatype.CreatePersistedEffectiveXmlSchemaDatatype();
			}
			else
			{
				_baseControl.Datatypepersisted = new EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype();
			}
		}
	}

	internal FormattingInfo FormattingInfo
	{
		get
		{
			return _formatingInfo;
		}
		set
		{
			_formatingInfo = value;
		}
	}

	internal RoundTripModel RoundTripModel => _roundTripModel;

	internal RuntimeRoundTripModel RuntimeRoundTripModel
	{
		get
		{
			return _runtimeRoundTripModel;
		}
		set
		{
			_runtimeRoundTripModel = value;
		}
	}

	internal Microsoft.Office.InfoPath.Server.SolutionLifetime.View View
	{
		get
		{
			return _view;
		}
		set
		{
			_view = value;
		}
	}

	internal bool IsBindable => Type != SnippetEntryType.Unbindable;

	internal SnippetElement()
	{
		_ctrlId = string.Empty;
		_serializedId = -1;
		_multipleBindingClass = -1;
		_postbackReason = PostbackReason.Default;
		_childSnippetElements = new List<SnippetElement>();
		_dataActions = new DataActions();
		_roundTripModel = RoundTripModel.NotNeeded;
		_runtimeRoundTripModel = RuntimeRoundTripModel.NotNeeded;
		_xmlToEdit = new XmlToEdit[0];
	}

	private ParsedXPath ValidateBindingXPath(ParsedXPath xPath, ConverterLogLocation logLocation)
	{
		if (!ParsedXPath.ValidateBindingXPath(xPath))
		{
			_baseControl.Solution.ConverterLog.Add(ConverterLogId.ConverterBindingXPathParsingFailed, logLocation, (xPath != null) ? xPath.ExpressionString : string.Empty);
		}
		return xPath;
	}

	internal void SetBindingXPath(ParsedXPath xPath, ConverterLogLocation logLocation)
	{
		_bindingXPath = ValidateBindingXPath(xPath, logLocation);
	}

	internal void SetUnsafeBindingXPath(ParsedXPath xPath)
	{
		_bindingXPath = xPath;
	}

	internal void SetItemBindingXPath(ParsedXPath xPath, ConverterLogLocation logLocation)
	{
		_itemBindingXPath = ValidateBindingXPath(xPath, logLocation);
	}

	internal void SetUnsafeItemBindingXPath(ParsedXPath xPath)
	{
		_itemBindingXPath = xPath;
	}

	internal ParsedXPath GetAbsoluteXPath()
	{
		SnippetElement snippetElement = this;
		if (snippetElement.Type == SnippetEntryType.CollectionItem)
		{
			snippetElement = snippetElement.Parent;
		}
		AspxInfoPathControl aspxControl = snippetElement.BaseControl.GetAspxControl(BrowserType.None);
		ParsedXPath parsedXPath = ((aspxControl.AbsoluteItemBinding == null) ? aspxControl.AbsoluteBinding : aspxControl.AbsoluteItemBinding);
		if (parsedXPath == null)
		{
			if (snippetElement.ItemBindingXPath != null || snippetElement.BindingXPath != null)
			{
				if (SerializedId == -1 && Parent == null)
				{
					if (!_isControlIdAdded)
					{
						_isControlIdAdded = true;
						if (_baseControl.LogLocation == null)
						{
							_baseControl.Solution.ConverterLog.Add(ConverterLogId.UnsupportedBindingExpression, ConverterLogLocation.Create());
						}
						else
						{
							_baseControl.Solution.ConverterLog.Add(ConverterLogId.UnsupportedBindingExpression, ConverterLogLocation.Create(_baseControl));
						}
					}
					return null;
				}
				parsedXPath = ParsedXPath.Combine(Parent.GetAbsoluteXPath(), (snippetElement.ItemBindingXPath == null) ? snippetElement.BindingXPath : snippetElement.ItemBindingXPath);
			}
			else
			{
				parsedXPath = Parent.GetAbsoluteXPath();
			}
		}
		return parsedXPath;
	}

	internal void MarkMultipleBoundCollectionDescendants()
	{
		foreach (SnippetElement childSnippetElement in _childSnippetElements)
		{
			childSnippetElement.IsMultipleBoundCollectionDescendant = true;
		}
	}

	internal int SetRoundtripModelToRequired(PostbackReason postbackReason, bool recordSqm, bool outputWarning, MarkForPostbackMode mode, bool useGenericWarning, int numberOfPrecedingWarnings, params string[] resourceParameters)
	{
		int num = 0;
		if (_roundTripModel == RoundTripModel.NotNeeded)
		{
			if ((mode == MarkForPostbackMode.AncestorsAndSelf || mode == MarkForPostbackMode.AncestorsOnly) && Parent != null)
			{
				num = Parent.SetRoundtripModelToRequired(postbackReason, recordSqm, outputWarning, (Type == SnippetEntryType.CollectionItem) ? MarkForPostbackMode.AncestorsOnly : MarkForPostbackMode.AncestorsAndSelf, true, 0);
			}
			if ((mode == MarkForPostbackMode.SelfOnly || mode == MarkForPostbackMode.AncestorsAndSelf) && _baseControl != null)
			{
				_roundTripModel = RoundTripModel.Required;
				if (Type == SnippetEntryType.CollectionItem)
				{
					num += Parent.SetRoundtripModelToRequired(postbackReason, recordSqm: true, outputWarning: true, MarkForPostbackMode.SelfOnly, useGenericWarning, numberOfPrecedingWarnings + num, resourceParameters);
				}
				else
				{
					Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int> value = null;
					PostbackSQMData.PostbackInfoMapping.TryGetValue(postbackReason, out value);
					int num2 = numberOfPrecedingWarnings + num;
					string text = ((num2 == 0) ? string.Empty : string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SnippetRoundtripNumberOfWarnings), new object[1] { num2 }));
					string text2 = ((postbackReason == PostbackReason.Default || resourceParameters == null || resourceParameters.Length == 0) ? InfoPathResourceManager.GetString(value.First) : string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(value.First), resourceParameters));
					if (_baseControl.CanBeMarkedForPostback)
					{
						if (_type != SnippetEntryType.CollectionItem && _baseControl.ControlManifest.UserAware && value != null)
						{
							if (_type != SnippetEntryType.Unbindable && (_bindingXPath != null || _itemBindingXPath != null))
							{
								_baseControl.Solution.SolutionHasCSAMarkedControls = true;
								if (useGenericWarning)
								{
									_baseControl.Solution.ConverterLog.Add(ConverterLogId.SnippetRoundtripAncestorMessage, ConverterLogLocation.Create(_baseControl));
								}
								else
								{
									_baseControl.Solution.ConverterLog.Add((_type == SnippetEntryType.Single) ? ConverterLogId.SnippetRoundtripLeafMessage : ConverterLogId.SnippetRoundtripStructuralMessage, ConverterLogLocation.Create(_baseControl), text2, text);
								}
								num++;
							}
							else if (postbackReason == PostbackReason.RulesButton)
							{
								_baseControl.Solution.ConverterLog.Add(ConverterLogId.SnippetRoundtripRulesButton, ConverterLogLocation.Create(_baseControl), resourceParameters);
							}
						}
					}
					else if (!useGenericWarning)
					{
						ConverterLogId messageId = ConverterLogId.ServerGenericError;
						bool flag = true;
						switch (postbackReason)
						{
						case PostbackReason.MultipleBindingSection:
							messageId = ConverterLogId.SnippetRoundtripFixedSectionMessage;
							break;
						case PostbackReason.MultipleBindingSectionChildren:
							messageId = ConverterLogId.SnippetRoundtripSectionWithDuplicateControlsMessage;
							break;
						case PostbackReason.MultipleBindingSectionRoot:
							messageId = ConverterLogId.SnippetRoundtripSectionBoundToRootMessage;
							break;
						default:
							flag = false;
							break;
						}
						if (_baseControl.ControlManifest.UserAware)
						{
							if (flag)
							{
								_baseControl.Solution.ConverterLog.Add(messageId, ConverterLogLocation.Create(_baseControl), GetAbsoluteXPath().ExpressionString, text);
								num++;
							}
							else if (num2 > 0)
							{
								_baseControl.Solution.ConverterLog.Add(ConverterLogId.SnippetRoundtripStructuralFixedMessage, ConverterLogLocation.Create(_baseControl), GetAbsoluteXPath().ExpressionString, text2, num2);
							}
						}
					}
					if (recordSqm)
					{
						_baseControl.Solution.PostViewConversionSqm.XPathAnalysisSQMData.IncrementCounter(value.Second, value.Third);
					}
					_postbackReason = postbackReason;
				}
			}
		}
		return num;
	}

	internal int SetRoundtripModelToRequired(PostbackReason postbackReason, params string[] resourceParameters)
	{
		return SetRoundtripModelToRequired(postbackReason, recordSqm: true, outputWarning: true, MarkForPostbackMode.AncestorsAndSelf, useGenericWarning: false, 0, resourceParameters);
	}

	internal int SetRoundtripModelToRequired(PostbackReason postbackReason, int numberOfPrecedingWarnings, params string[] resourceParameters)
	{
		return SetRoundtripModelToRequired(postbackReason, recordSqm: true, outputWarning: true, MarkForPostbackMode.AncestorsAndSelf, useGenericWarning: false, numberOfPrecedingWarnings, resourceParameters);
	}

	internal void SetRoundtripModelToForbidden()
	{
		_roundTripModel = RoundTripModel.Forbidden;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819949420u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Set to Never on control {0}", _id);
		}
	}

	internal void SetRoundtripModelToAlways()
	{
		_roundTripModel = RoundTripModel.Required;
		_postbackReason = PostbackReason.DesignerSpecifiedAlways;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819949422u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Set to Always on control {0}", _id);
		}
	}

	internal void SetRoundtripModelToAuto()
	{
		_roundTripModel = RoundTripModel.NotNeeded;
		_postbackReason = PostbackReason.Default;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1819949424u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RoundTrip Settings: Set to Auto on control {0}", _id);
		}
	}

	internal void CopyRoundtripModelToContainer(SnippetElement containerSnippetElement)
	{
		containerSnippetElement._roundTripModel = _roundTripModel;
	}

	internal void CalulateAndSetRuntimeRoundTripModel()
	{
		for (SnippetElement snippetElement = this; snippetElement != null; snippetElement = snippetElement.Parent)
		{
			ParsedXPath parsedXPath = snippetElement.ItemBindingXPath;
			if (parsedXPath == null)
			{
				parsedXPath = snippetElement.BindingXPath;
			}
			if (parsedXPath != null && parsedXPath.ExpressionString.Contains("xdXDocument:GetDOM"))
			{
				snippetElement.RuntimeRoundTripModel = RuntimeRoundTripModel.MaybeNeeded;
			}
		}
	}

	internal bool IsDescendantOf(SnippetElement snippetElement)
	{
		for (SnippetElement parent = Parent; parent != null; parent = parent.Parent)
		{
			if (parent == snippetElement)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_id);
		writer.Write(_ctrlId);
		writer.Write(_serializedId);
		writer.Write((int)_type);
		ParsedXPath.SerializationHelper.Serialize(writer, _bindingXPath);
		ParsedXPath.SerializationHelper.Serialize(writer, _itemBindingXPath);
		writer.WriteObjectArray(_xmlToEdit, delegate(EnhancedBinaryWriter innerWriter, XmlToEdit item)
		{
			innerWriter.Write(item.Name);
		});
		if (_formatingInfo == null)
		{
			writer.Write(0);
		}
		else if (_formatingInfo is NumberFormattingInfo)
		{
			writer.Write(2);
			((NumberFormattingInfo)_formatingInfo).Serialize(writer);
		}
		else
		{
			if (!(_formatingInfo is DateFormattingInfo))
			{
				throw new InfoPathException();
			}
			writer.Write(1);
			((DateFormattingInfo)_formatingInfo).Serialize(writer);
		}
		writer.Write((_parent != null) ? _parent.SerializedId : (-1));
		writer.Write(_siblingIndex);
		writer.Write(_multipleBindingClass);
		writer.Write(_isMultipleBoundCollectionDescendant);
		writer.Write((int)_roundTripModel);
		writer.Write((int)_runtimeRoundTripModel);
		writer.Write((int)_postbackReason);
	}

	public virtual void Deserialize(EnhancedBinaryReader reader, Solution solution, SnippetTree snippetTree, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
		_view = view;
		_id = reader.ReadString();
		_ctrlId = reader.ReadString();
		_serializedId = reader.ReadInt32();
		_type = (SnippetEntryType)reader.ReadInt32();
		_childSnippetElements = new List<SnippetElement>();
		_bindingXPath = serializationHelper.Deserialize(reader);
		_itemBindingXPath = serializationHelper.Deserialize(reader);
		_xmlToEdit = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerWriter, out XmlToEdit item)
		{
			string key = reader.ReadString();
			item = view.Editing.XmlToEditItems[key];
		});
		FormattingTypes formattingTypes = (FormattingTypes)reader.ReadInt32();
		switch (formattingTypes)
		{
		case FormattingTypes.DateTime:
			_formatingInfo = new DateFormattingInfo(reader);
			break;
		case FormattingTypes.None:
			_formatingInfo = null;
			break;
		case FormattingTypes.Number:
			_formatingInfo = new NumberFormattingInfo(reader);
			break;
		default:
		{
			int num = (int)formattingTypes;
			throw new NotImplementedException("This formatting info is not supported. Type = " + num.ToString(CultureInfo.InvariantCulture));
		}
		}
		int num2 = reader.ReadInt32();
		if (num2 >= 0)
		{
			_parent = snippetTree.GetSnippetById(num2);
			_parent.ChildSnippetElements.Add(this);
		}
		else
		{
			_parent = null;
		}
		_siblingIndex = reader.ReadInt32();
		_multipleBindingClass = reader.ReadInt32();
		_isMultipleBoundCollectionDescendant = reader.ReadBoolean();
		_roundTripModel = (RoundTripModel)reader.ReadInt32();
		_runtimeRoundTripModel = (RuntimeRoundTripModel)reader.ReadInt32();
		_postbackReason = (PostbackReason)reader.ReadInt32();
		_dataActions = null;
	}
}
