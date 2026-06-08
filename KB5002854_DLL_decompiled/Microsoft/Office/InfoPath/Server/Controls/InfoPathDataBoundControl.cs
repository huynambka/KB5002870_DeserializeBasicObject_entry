using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InfoPathDataBoundControl : DataBoundControl
{
	private WebControl _partnerControl;

	private string _dataSourceName;

	private InfoPathDataSourceView _dataSourceView;

	private bool _isPostBack;

	private SnippetElement _snippetElement;

	private XPathNavigator _boundNode;

	private Document _document;

	private int _controlStateIndex;

	internal string DataSourceName
	{
		get
		{
			return _dataSourceName;
		}
		set
		{
			_dataSourceName = value;
		}
	}

	internal Document Document
	{
		set
		{
			_document = value;
		}
	}

	internal SnippetElement SnippetElement => _snippetElement;

	internal XPathNavigator BoundNode
	{
		get
		{
			return _boundNode;
		}
		set
		{
			_boundNode = value;
		}
	}

	internal int ControlStateIndex => _controlStateIndex;

	internal string XmlToEdit => ((IInfoPathSupport)_partnerControl).XmlToEdit;

	internal IInfoPathSupport InfoPathSupportControl => (IInfoPathSupport)_partnerControl;

	internal InfoPathDataBoundControl(WebControl control, string renderID, bool isPostBack, Document document, int controlID, SnippetElement snippetElement)
	{
		if (control is IInfoPathSupport)
		{
			ID = renderID + controlID;
			_partnerControl = control;
			_isPostBack = isPostBack;
			_snippetElement = snippetElement;
			_document = document;
			_controlStateIndex = controlID;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Controls.Add(_partnerControl);
	}

	protected override void OnPagePreLoad(object sender, EventArgs e)
	{
		base.OnPagePreLoad(sender, e);
		InitialPageLoad(null, isDataSourceViewCreated: true);
	}

	internal void InitialPageLoad(InfoPathDataSourceControl control, bool isDataSourceViewCreated)
	{
		if (isDataSourceViewCreated)
		{
			_dataSourceView = GetData() as InfoPathDataSourceView;
		}
		else if (control != null)
		{
			_dataSourceView = control.DataSourceView;
		}
		_dataSourceView.DataSourceName = _dataSourceName;
		_dataSourceView.DataSourceViewChanged += dataSourceView_DataSourceViewChanged;
		if (!_isPostBack)
		{
			_dataSourceView.Select(null, OnDataSourceCallback);
			base.RequiresDataBinding = false;
		}
	}

	protected override void PerformSelect()
	{
		if (base.RequiresDataBinding && _dataSourceView == null)
		{
			InitialPageLoad(null, isDataSourceViewCreated: true);
			if (_dataSourceView != null && base.RequiresDataBinding)
			{
				_dataSourceView.Select(null, OnDataSourceCallback);
			}
			MarkAsDataBound();
		}
	}

	internal void dataSourceView_DataSourceViewChanged(object sender, EventArgs e)
	{
		if (_dataSourceView != null)
		{
			_dataSourceView.Select(null, OnDataSourceCallback);
		}
	}

	internal void OnDataSourceCallbackInternal()
	{
		OnDataSourceCallback(null);
	}

	private void OnDataSourceCallback(IEnumerable dataEnumerator)
	{
		XmlDocument xmlDocument = null;
		if (dataEnumerator != null)
		{
			if (!(dataEnumerator is XmlDocument infoPathXmlDocument))
			{
				ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose);
			}
			else
			{
				ExecuteDataBinding(infoPathXmlDocument);
			}
		}
		else
		{
			xmlDocument = _document.MainXml;
		}
	}

	private void ExecuteDataBinding(XmlDocument infoPathXmlDocument)
	{
		IInfoPathSupport infoPathSupport = _partnerControl as IInfoPathSupport;
		InfoPathSupportImpl infoPathSupportImpl = infoPathSupport as InfoPathSupportImpl;
		if (infoPathSupport == null)
		{
			ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose);
		}
		else
		{
			if (infoPathSupportImpl == null)
			{
				return;
			}
			switch (infoPathSupport.GetBindType)
			{
			case InfoPathBindDataType.BindAsObject:
				SerializeToObject(infoPathXmlDocument);
				break;
			case InfoPathBindDataType.BindAsXmlString:
				BindAsXml(infoPathXmlDocument, infoPathSupport);
				break;
			case InfoPathBindDataType.BindAsXmlDocument:
				using (new InfoPathXmlDocument.InternalBehaviorPermitted(_document.MainXml, permitInternalBehavior: true))
				{
					XPathNavigator xPathNavigator = null;
					if (BoundNode != null)
					{
						xPathNavigator = BoundNode;
					}
					if (_snippetElement != null && _snippetElement.BaseControl != null && _snippetElement.BaseControl.ObjectTagDictionary != null)
					{
						infoPathSupportImpl.ControlProperties = _snippetElement.BaseControl.ObjectTagDictionary;
						infoPathSupport.ShowCannotBeBlankError(((CustomControl)_snippetElement.BaseControl).SelectionRequired, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlCannotBeEmpty));
						if (_snippetElement.BaseControl is CustomControl customControl)
						{
							infoPathSupportImpl.ExtendedXPathList = customControl.XPathList;
						}
					}
					if (xPathNavigator == null)
					{
						break;
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831891317u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "InfoPathDataBoundControl.ExecuteDataBinding() - Calling Bind() on custom control");
					}
					try
					{
						if (infoPathSupport.UpdatesDomDirectly)
						{
							ULS.SendTraceTag(1831891318u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "InfoPathDataBoundControl.ExecuteDataBinding() - UpdateDomDirectly is true");
							infoPathSupport.Bind(xPathNavigator.CreateNavigator(), _document.MainXml);
						}
						else
						{
							XPathNavigator xPathNavigator2 = xPathNavigator.CreateNavigator();
							infoPathSupportImpl.SetDocumentAndNode(_document, xPathNavigator2);
							infoPathSupport.Bind(xPathNavigator2);
						}
					}
					catch (Exception)
					{
						ULS.SendTraceTag(1831891319u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Error binding custom control data - InfoPathDataBoundControl.SerializeToObject");
						throw;
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831891321u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "InfoPathDataBoundControl.ExecuteDataBinding() Returned from custom control Bind()");
					}
					break;
				}
			}
		}
	}

	private static void BindAsXml(XmlDocument infoPathXmlDocument, IInfoPathSupport iinfopathSupport)
	{
		string o = infoPathXmlDocument.OuterXml.ToString();
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831891322u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Calling bind() on a partner control");
		}
		iinfopathSupport.Bind(o);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831891504u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Returned from partner control bind()");
		}
	}

	private void SerializeToObject(IEnumerable dataEnumerator)
	{
		IInfoPathSupport infoPathSupport = (IInfoPathSupport)_partnerControl;
		XmlSerializer xmlSerializer = null;
		if (!(_partnerControl.GetType() != ((IInfoPathSupport)_partnerControl).GetBindObjectType))
		{
			return;
		}
		xmlSerializer = new XmlSerializer(((IInfoPathSupport)_partnerControl).GetBindObjectType);
		using MemoryStream memoryStream = new MemoryStream();
		ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
		string s = ((InfoPathXmlDocument)dataEnumerator).OuterXml.ToString();
		byte[] bytes = aSCIIEncoding.GetBytes(s);
		if (bytes.Length <= 0)
		{
			return;
		}
		memoryStream.Write(bytes, 0, bytes.Length);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		XmlReader xmlReader = XmlReader.Create(memoryStream, new XmlReaderSettings
		{
			XmlResolver = null
		});
		object obj = xmlSerializer.Deserialize(xmlReader);
		if (obj != null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831891509u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Calling bind() on a partner control");
			}
			try
			{
				infoPathSupport.Bind(obj);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(1831891510u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Error binding custom control data - InfoPathDataBoundControl.SerializeToObject");
				throw;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831891512u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Returned from partner control bind()");
			}
		}
	}
}
