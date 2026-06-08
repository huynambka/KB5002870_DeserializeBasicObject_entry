using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class RuntimeOptimizations : ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private bool _viewIsImmutableForFirstRequest;

	private int _initialRequestLocale;

	private byte[] _initialRequestSessionState;

	private byte[] _initialUserMessages;

	private byte[] _initialRequestViewDataTreeOfDefaultView;

	private byte[] _initialVerionState;

	internal bool CanOptimizeFirstRequest
	{
		get
		{
			if (_viewIsImmutableForFirstRequest)
			{
				return _initialRequestLocale == Thread.CurrentThread.CurrentCulture.LCID;
			}
			return false;
		}
	}

	internal RuntimeOptimizations(Solution solution)
	{
		_solution = solution;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_viewIsImmutableForFirstRequest);
		if (_viewIsImmutableForFirstRequest)
		{
			writer.WriteArray(_initialRequestSessionState, _initialRequestSessionState.Length);
			writer.WriteArray(_initialUserMessages, _initialUserMessages.Length);
			writer.WriteArray(_initialRequestViewDataTreeOfDefaultView, _initialRequestViewDataTreeOfDefaultView.Length);
			writer.WriteArray(_initialVerionState, _initialVerionState.Length);
			writer.Write(_initialRequestLocale);
		}
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_viewIsImmutableForFirstRequest = reader.ReadBoolean();
		if (_viewIsImmutableForFirstRequest)
		{
			_initialRequestSessionState = reader.ReadByteArray();
			_initialUserMessages = reader.ReadByteArray();
			_initialRequestViewDataTreeOfDefaultView = reader.ReadByteArray();
			_initialVerionState = reader.ReadByteArray();
			_initialRequestLocale = reader.ReadInt32();
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal void AnalyzeForFirstRequest()
	{
		_viewIsImmutableForFirstRequest = _solution.ViewIsImmutableForFirstRequest();
		if (_viewIsImmutableForFirstRequest)
		{
			CacheFirstRequestData();
		}
	}

	private void CacheFirstRequestData()
	{
		InfoPathXmlDocument infoPathXmlDocument = _solution.Files.InstantiateTemplateFile();
		DocumentMetaInformation documentMetaInformation = new DocumentMetaInformation(infoPathXmlDocument);
		documentMetaInformation.AbsoluteSolutionLocation = string.Empty;
		documentMetaInformation.SaveLocation = string.Empty;
		Document document = null;
		try
		{
			Document.OpenParameters openParameters = new Document.OpenParameters();
			openParameters.CheckVersionUpgrade = false;
			openParameters.SetIgnoreQuiescing();
			openParameters.IsNewFromSolution = true;
			openParameters.FormID = string.Empty;
			document = Document.OpenDocumentWithSolution(null, null, _solution, documentMetaInformation, null, openParameters);
		}
		catch (SchemaValidationException ex)
		{
			_solution.ConverterLog.Add(ConverterLogId.InvalidTemplateFOrFirstRequestOptimization, ConverterLogLocation.NoInformation(), ex.Errors[0].Message);
		}
		document.NormalizeForCaching();
		MemoryStream memoryStream = new MemoryStream();
		using (TextWriter writer = new StreamWriter(memoryStream, Encoding.UTF8))
		{
			using ScriptWriter writer2 = new ScriptWriter(writer);
			View defaultView = _solution.Views.DefaultView;
			defaultView.ViewControl.RenderClientViewData(infoPathXmlDocument.CreateNavigator(), document, writer2);
		}
		_initialRequestViewDataTreeOfDefaultView = memoryStream.ToArray();
		MemoryStream memoryStream2 = new MemoryStream();
		using (TextWriter writer3 = new StreamWriter(memoryStream2, Encoding.UTF8))
		{
			using ScriptWriter writer4 = new ScriptWriter(writer3);
			document.UserMessages.Render(writer4);
		}
		_initialUserMessages = memoryStream2.ToArray();
		document.WriteSerializedState(out _initialRequestSessionState, out _initialVerionState);
		if (!document.Base64DataStorage.IsEmpty)
		{
			_viewIsImmutableForFirstRequest = false;
			_initialRequestLocale = 0;
			_initialRequestSessionState = null;
			_initialVerionState = null;
		}
		else
		{
			_initialRequestLocale = Thread.CurrentThread.CurrentCulture.LCID;
		}
		document.ShutdownGlobalState();
	}

	internal void WriteViewDataTree(ScriptWriter writer)
	{
		writer.WriteUnSafeInternalByteArrayAsValue(_initialRequestViewDataTreeOfDefaultView, Encoding.UTF8);
	}

	internal void WriteUserMessages(ScriptWriter writer)
	{
		writer.WriteUnSafeInternalByteArrayAsValue(_initialUserMessages, Encoding.UTF8);
	}

	internal void GetSessionState(out byte[] serializedSessionState, out byte[] serializedVersionState)
	{
		serializedSessionState = _initialRequestSessionState;
		serializedVersionState = _initialVerionState;
	}
}
