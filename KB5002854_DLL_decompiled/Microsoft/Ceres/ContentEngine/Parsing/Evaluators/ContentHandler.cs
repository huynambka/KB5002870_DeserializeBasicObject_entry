using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.ContentEngine.Parsing.Component;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.BuiltInFields;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Structural;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal sealed class ContentHandler : IContentHandler
{
	private sealed class MetaDocument
	{
		private readonly Document root;

		private Document currentDocument;

		internal int CurrentEmbeddedPropertyIndex { get; private set; }

		internal IDictionary<string, Stack<ContentHandlerAnnotation>> OpenAnnotations => currentDocument.OpenAnnotations;

		internal bool IsCurrentRoot => object.ReferenceEquals(currentDocument, root);

		internal bool IsInitialized => currentDocument != null;

		public MetaDocument()
		{
			CurrentEmbeddedPropertyIndex = -1;
			root = new Document(null, CurrentEmbeddedPropertyIndex);
		}

		public void StartDocument()
		{
			if (currentDocument == null)
			{
				currentDocument = root;
				return;
			}
			CurrentEmbeddedPropertyIndex++;
			currentDocument = currentDocument.StartDocument(CurrentEmbeddedPropertyIndex);
		}

		public void EndDocument()
		{
			currentDocument = currentDocument.EndDocument();
		}

		public void AddAnnotation(ContentHandlerAnnotation annotation)
		{
			currentDocument.AddAnnotation(annotation);
		}

		public IEnumerable<IDictionary<string, object>> GetEmbeddedProperties()
		{
			if (root.EmbeddedDocuments == null)
			{
				yield break;
			}
			IList<Document> embeddedDocs = root.EmbeddedDocuments;
			foreach (Document embeddedDoc in embeddedDocs)
			{
				foreach (IDictionary<string, object> allProperty in embeddedDoc.GetAllProperties())
				{
					yield return allProperty;
				}
			}
		}

		public IDictionary<string, object> GetProperties()
		{
			return root.DocumentProperties;
		}

		public void SetProperty(string propertyName, object propertyValue)
		{
			if (currentDocument == null)
			{
				root.SetProperty(propertyName, propertyValue);
			}
			else
			{
				currentDocument.SetProperty(propertyName, propertyValue);
			}
		}

		public void AddProperty<T>(string propertyName, T propertyData)
		{
			if (currentDocument == null)
			{
				root.AddProperty(propertyName, propertyData);
			}
			else
			{
				currentDocument.AddProperty(propertyName, propertyData);
			}
		}

		public void AddProperty<T>(string propertyName, IEnumerable<T> propertyData)
		{
			if (currentDocument == null)
			{
				root.AddProperty(propertyName, propertyData);
			}
			else
			{
				currentDocument.AddProperty(propertyName, propertyData);
			}
		}

		public bool TryGetProperty(string propertyName, out object propData)
		{
			if (currentDocument == null)
			{
				return root.TryGetProperty(propertyName, out propData);
			}
			return currentDocument.TryGetProperty(propertyName, out propData);
		}

		public void AddError(string documentId, ParsingErrorCode errorCode, long internalErrorCode, string message, bool fatal)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (currentDocument == null)
			{
				root.AddError(documentId, errorCode, internalErrorCode, message, fatal);
			}
			else
			{
				currentDocument.AddError(documentId, errorCode, internalErrorCode, message, fatal);
			}
		}

		internal IEnumerable<EvaluationException> GetErrors()
		{
			return root.Errors;
		}

		internal IEnumerable<EvaluationException> GetEmbeddedErrors()
		{
			if (root.EmbeddedDocuments == null)
			{
				yield break;
			}
			foreach (Document doc in root.EmbeddedDocuments)
			{
				foreach (EvaluationException allError in doc.GetAllErrors())
				{
					yield return allError;
				}
			}
		}
	}

	private sealed class Document
	{
		private readonly Document parentDocument;

		private readonly IDictionary<string, Stack<ContentHandlerAnnotation>> openAnnotations;

		private readonly IDictionary<string, object> properties;

		private readonly IList<EvaluationException> errors;

		private int embeddedPropertyIndex;

		internal IList<Document> EmbeddedDocuments { get; set; }

		public IDictionary<string, Stack<ContentHandlerAnnotation>> OpenAnnotations => openAnnotations;

		public IDictionary<string, object> DocumentProperties => properties;

		public IEnumerable<EvaluationException> Errors => errors;

		internal Document(Document parent, int propertyIndex)
		{
			parentDocument = parent;
			embeddedPropertyIndex = propertyIndex;
			openAnnotations = new Dictionary<string, Stack<ContentHandlerAnnotation>>();
			properties = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			errors = new List<EvaluationException>(2);
		}

		public Document StartDocument(int propertyIndex)
		{
			if (EmbeddedDocuments == null)
			{
				EmbeddedDocuments = new List<Document>(5);
			}
			Document document = new Document(this, propertyIndex);
			EmbeddedDocuments.Add(document);
			return document;
		}

		public Document EndDocument()
		{
			return parentDocument;
		}

		public IEnumerable<IDictionary<string, object>> GetAllProperties()
		{
			yield return properties;
			if (EmbeddedDocuments == null)
			{
				yield break;
			}
			foreach (Document childDocument in EmbeddedDocuments)
			{
				foreach (IDictionary<string, object> allProperty in childDocument.GetAllProperties())
				{
					yield return allProperty;
				}
			}
		}

		public bool TryGetProperty(string name, out object propData)
		{
			return properties.TryGetValue(name, out propData);
		}

		public void AddAnnotation(ContentHandlerAnnotation annotation)
		{
			if (!openAnnotations.TryGetValue(annotation.Name, out var value))
			{
				value = new Stack<ContentHandlerAnnotation>();
				openAnnotations.Add(annotation.Name, value);
			}
			value.Push(annotation);
		}

		public void SetProperty(string propertyName, object propertyValue)
		{
			properties[propertyName] = propertyValue;
		}

		public void AddProperty<T>(string propertyName, IEnumerable<T> propertyValue)
		{
			if (!properties.TryGetValue(propertyName, out var value))
			{
				properties.Add(propertyName, new List<T>(propertyValue));
				return;
			}
			if (value is List<T> list)
			{
				list.AddRange(propertyValue);
				return;
			}
			try
			{
				T item = (T)value;
				List<T> list2 = new List<T>();
				list2.Add(item);
				List<T> list3 = list2;
				list3.AddRange(propertyValue);
				properties[propertyName] = list3;
			}
			catch (InvalidCastException)
			{
			}
		}

		public void AddProperty<T>(string propertyName, T propertyValue)
		{
			if (!properties.TryGetValue(propertyName, out var value))
			{
				properties.Add(propertyName, propertyValue);
				return;
			}
			if (value is List<T> list)
			{
				list.Add(propertyValue);
				return;
			}
			try
			{
				T item = (T)value;
				List<T> list2 = new List<T>();
				list2.Add(item);
				list2.Add(propertyValue);
				List<T> value2 = list2;
				properties[propertyName] = value2;
			}
			catch (InvalidCastException)
			{
			}
		}

		public void AddError(string documentId, ParsingErrorCode errorCode, long internalErrorCode, string message, bool fatal)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			EvaluationException item = ParsingProcessingErrors.CreateError(errorCode, (Exception)new ParsingException(errorCode, internalErrorCode, message, true), documentId, message);
			errors.Add(item);
		}

		internal IEnumerable<EvaluationException> GetAllErrors()
		{
			foreach (EvaluationException error in errors)
			{
				yield return error;
			}
			if (EmbeddedDocuments == null)
			{
				yield break;
			}
			foreach (Document childDocument in EmbeddedDocuments)
			{
				foreach (EvaluationException allError in childDocument.GetAllErrors())
				{
					yield return allError;
				}
			}
		}
	}

	internal static class SizeAggregator
	{
		private const int AggregationLimit = 10000;

		internal const string LogTemplate = "For the last {0} documents, the DocumentParser has output {1} characters from the root document and skipped {2} characters for embedded documents. {3} of these documents were compound.";

		private static readonly object LockObject = new object();

		private static long mainSizeSum;

		private static long embeddedSizeSum;

		private static int numCompounds;

		private static int numAggregations;

		internal static string LogMessage => string.Format(CultureInfo.InvariantCulture, "For the last {0} documents, the DocumentParser has output {1} characters from the root document and skipped {2} characters for embedded documents. {3} of these documents were compound.", numAggregations, mainSizeSum, embeddedSizeSum, numCompounds);

		internal static void Reset()
		{
			lock (LockObject)
			{
				mainSizeSum = 0L;
				embeddedSizeSum = 0L;
				numAggregations = 0;
				numCompounds = 0;
			}
		}

		internal static void AddCharacterCount(long mainDocSize, long embeddedDocSize, bool isCompound)
		{
			long num;
			long num2;
			int num3;
			lock (LockObject)
			{
				if (numAggregations < 10000)
				{
					mainSizeSum += mainDocSize;
					embeddedSizeSum += embeddedDocSize;
					numAggregations++;
					numCompounds += (isCompound ? 1 : 0);
					return;
				}
				num = mainSizeSum;
				num2 = embeddedSizeSum;
				num3 = numCompounds;
				numCompounds = 0;
				numAggregations = 0;
				mainSizeSum = 0L;
				embeddedSizeSum = 0L;
			}
			ULS.SendTraceTag(4211223u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "For the last {0} documents, the DocumentParser has output {1} characters from the root document and skipped {2} characters for embedded documents. {3} of these documents were compound.", new object[4] { 10000, num, num2, num3 });
		}
	}

	private const string ComponentName = "ContentHandler - ";

	private const string Paragraph = "paragraph";

	private const string EmbeddedDoc = "embedded";

	private static readonly ListDescriptor<string> StringListType;

	private static readonly ListDescriptor<bool?> BoolListType;

	private static readonly ListDescriptor<int?> IntListType;

	private static readonly ListDescriptor<DateTime?> DateTimeListType;

	private static readonly ListDescriptor<double?> DoubleListType;

	private static readonly ListDescriptor<long?> LongListType;

	private readonly IUpdateableTextualField contentField;

	private IAnnotationStoreReadWriter annotationWriter;

	private MetaDocument metaDocument = new MetaDocument();

	private readonly string operatorLabel;

	private readonly List<BinaryArtifactData> artifacts = new List<BinaryArtifactData>();

	private long rootSize;

	public ParsingStatus ResultStatus { get; private set; }

	public DocumentClass DocumentClass { get; private set; }

	public int InvalidCodePointCharCount { get; private set; }

	public string FormatId { get; private set; }

	public string FormatName { get; private set; }

	public string MimeType { get; private set; }

	public string Encoding { get; private set; }

	public string Title { get; private set; }

	public string FormatIdFieldName { get; set; }

	public IAnnotationProcessor AnnotationProcessor { get; set; }

	public FormatHandlerType FormatHandlerType { get; private set; }

	public bool Sandboxed { get; private set; }

	public long InputLength { get; private set; }

	public string DocumentId { get; set; }

	public bool IsCompound { get; set; }

	public int EmbeddedCount
	{
		get
		{
			if (IsCompound)
			{
				return metaDocument.CurrentEmbeddedPropertyIndex + 1;
			}
			return 0;
		}
	}

	static ContentHandler()
	{
		StringListType = StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType);
		BoolListType = StandardFields.ListDescriptor<bool?>((ITypeDescriptor)(object)BuiltInTypes.BooleanType);
		IntListType = StandardFields.ListDescriptor<int?>((ITypeDescriptor)(object)BuiltInTypes.Int32Type);
		DateTimeListType = StandardFields.ListDescriptor<DateTime?>((ITypeDescriptor)(object)BuiltInTypes.DateTimeType);
		DoubleListType = StandardFields.ListDescriptor<double?>((ITypeDescriptor)(object)BuiltInTypes.DoubleType);
		LongListType = StandardFields.ListDescriptor<long?>((ITypeDescriptor)(object)BuiltInTypes.Int64Type);
	}

	public ContentHandler(string operatorLabel, IUpdateableTextualField contentField)
	{
		this.contentField = contentField;
		this.operatorLabel = operatorLabel;
		if (contentField == null)
		{
			throw new ArgumentException("The textual field where parsed content is written cannot be NULL", "contentField");
		}
		contentField.ResetFieldAndAnnotations();
		InvalidCodePointCharCount = 0;
		FormatIdFieldName = "FormatId";
	}

	public void StartDocument()
	{
		if (!metaDocument.IsInitialized)
		{
			ResultStatus = (ParsingStatus)0;
			InputLength = 0L;
		}
		else
		{
			IsCompound = true;
			StartAnnotation("embedded", new Dictionary<string, string> { 
			{
				"propertiesIndex",
				(metaDocument.CurrentEmbeddedPropertyIndex + 1).ToString(CultureInfo.InvariantCulture)
			} });
		}
		metaDocument.StartDocument();
	}

	public void EndDocument(long inputLength, ParsingStatus status)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Invalid comparison between Unknown and I4
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		KeyValuePair<string, Stack<ContentHandlerAnnotation>>[] array = metaDocument.OpenAnnotations.ToArray();
		KeyValuePair<string, Stack<ContentHandlerAnnotation>>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<string, Stack<ContentHandlerAnnotation>> keyValuePair = array2[i];
			string key = keyValuePair.Key;
			Stack<ContentHandlerAnnotation> value = keyValuePair.Value;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100))
			{
				string text = "Content handler was notified about the end of the document/embedded document, but an annotation named '{0}' is still open. This annotation is going to be automatically closed.";
				ULS.SendTraceTag(3688469u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ContentHandler - " + text, new object[1] { key });
			}
			while (value.Count > 0)
			{
				EndAnnotation(key);
			}
		}
		if (metaDocument.IsCurrentRoot)
		{
			if (annotationWriter != null)
			{
				annotationWriter.Checkpoint(Range.Create(((ITextualField)contentField).ContentSize));
				((IAnnotationStoreReader)annotationWriter).Close();
			}
			contentField.Seal();
			GetGoodTitle();
		}
		else
		{
			metaDocument.EndDocument();
			EndAnnotation("embedded");
		}
		InputLength += inputLength;
		if ((int)status == 2 || ((int)ResultStatus != 2 && (int)status != 0))
		{
			ResultStatus = status;
		}
	}

	private void GetGoodTitle()
	{
		string text = null;
		if (metaDocument.TryGetProperty("title", out var propData) && propData != null)
		{
			string text2 = propData as string;
			string text3 = null;
			if (text2 != null)
			{
				text3 = text2;
			}
			else if (propData is IList<string> { Count: >0 } list)
			{
				text3 = list[0];
			}
			if (text3 != null && !BadTitleDetector.IsBadTitleForFormat(text2, FormatName))
			{
				text = text3.Trim();
			}
			metaDocument.SetProperty("title", text);
		}
		Title = text;
	}

	public void DocumentFormat(string formatId, string formatName, string mimeType, DocumentClass documentClass, Encoding encoding, FormatHandlerType formatHandlerType, bool sandboxed)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (metaDocument.IsCurrentRoot)
		{
			FormatId = formatId;
			FormatName = formatName;
			MimeType = mimeType;
			DocumentClass = documentClass;
			Encoding = encoding?.WebName;
			FormatHandlerType = formatHandlerType;
			Sandboxed = sandboxed;
			AddProperty(FormatIdFieldName, formatId);
		}
		else
		{
			Property(FormatIdFieldName, formatId);
			Property("Format", formatName);
			Property("MimeType", mimeType);
			Property("documentClass", Enum.GetName(typeof(DocumentClass), documentClass));
			Property("encoding", (encoding == null) ? string.Empty : encoding.WebName);
			Property("formatHandlerType", ((object)formatHandlerType).ToString());
			Property("sandboxed", sandboxed);
		}
	}

	public void TextualContent(char[] content, int start, int length)
	{
		if (content == null || length == 0)
		{
			return;
		}
		try
		{
			contentField.Append(new string(content, start, length));
			rootSize += length;
		}
		catch (ArgumentException)
		{
			bool flag = false;
			for (int i = 0; i < content.Length; i++)
			{
				if (ParsingUtils.IsInvalidCodePoint(content, i))
				{
					content[i] = ' ';
					flag = true;
					InvalidCodePointCharCount++;
				}
			}
			if (flag)
			{
				contentField.Append(new string(content, start, length));
				rootSize += length;
				return;
			}
			throw;
		}
	}

	public void StartAnnotation(string name, IDictionary<string, string> annotationProperties)
	{
		if (name != null)
		{
			ContentHandlerAnnotation annotation = new ContentHandlerAnnotation(name, ((ITextualField)contentField).ContentSize, annotationProperties);
			ContentHandlerAnnotation annotation2 = AnnotationProcessor.ProcessAnnotation(annotation);
			metaDocument.AddAnnotation(annotation2);
		}
	}

	public void EndAnnotation(string name)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (name == null)
		{
			return;
		}
		IDictionary<string, Stack<ContentHandlerAnnotation>> openAnnotations = metaDocument.OpenAnnotations;
		if (openAnnotations.TryGetValue(name, out var value))
		{
			if (value.Count > 0)
			{
				ContentHandlerAnnotation contentHandlerAnnotation = value.Pop();
				if (value.Count == 0)
				{
					openAnnotations.Remove(name);
				}
				if (annotationWriter == null)
				{
					annotationWriter = ((IAnnotatableField)contentField).AnnotationStore.OpenReadWriter(operatorLabel);
				}
				IUpdatableAnnotation val = ((!string.Equals(contentHandlerAnnotation.Name, "paragraph")) ? annotationWriter.Create(contentHandlerAnnotation.Name, new Range(contentHandlerAnnotation.StartPos, ((ITextualField)contentField).ContentSize), contentHandlerAnnotation.Properties) : annotationWriter.Create(contentHandlerAnnotation.Name, new Range(contentHandlerAnnotation.StartPos, ((ITextualField)contentField).ContentSize), (StructuralTypes)1));
				annotationWriter.Add(val);
			}
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(3688470u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ContentHandler - Content handler was notified about the end of an annotation with the name '{0}', but the content handler has no information about an open annotation with this name. The received end annotation is going to be ignored.", new object[1] { name });
		}
	}

	private bool ValidatePropertyName(string propertyName)
	{
		int length = propertyName.Length;
		for (int i = 0; i < length; i++)
		{
			if (char.IsControl(propertyName[i]) || ParsingUtils.IsInvalidCodePoint(propertyName, i))
			{
				ULS.SendTraceTag(3688471u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, "{0} Property in document '{1}' contains one or more invalid characters and won't be parsed.", new object[2] { "ContentHandler - ", DocumentId });
				return false;
			}
		}
		return true;
	}

	private void AddProperty<T>(string propertyName, T propertyValue)
	{
		if (ValidatePropertyName(propertyName))
		{
			metaDocument.AddProperty(propertyName, propertyValue);
		}
	}

	private void AddProperty<T>(string propertyName, IEnumerable<T> values)
	{
		if (ValidatePropertyName(propertyName))
		{
			metaDocument.AddProperty(propertyName, values);
		}
	}

	public void Property(string name, string value)
	{
		if (!string.IsNullOrEmpty(value) && IsStringPropertyEncodingValid(name, value))
		{
			AddProperty(name, value);
		}
	}

	public void Property(string name, IEnumerable<string> value)
	{
		AddProperty(name, value.Where((string s) => !string.IsNullOrEmpty(s) && IsStringPropertyEncodingValid(name, s)));
	}

	public void Property(string name, int value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<int> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, byte value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<byte> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, short value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<short> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, long value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<long> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, float value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<float> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, double value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<double> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, bool value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<bool> value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, DateTime value)
	{
		AddProperty(name, value);
	}

	public void Property(string name, IEnumerable<DateTime> value)
	{
		AddProperty(name, value);
	}

	public void BinaryArtifact(string mimeType, byte[] value)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4297733u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ContentHandler - Received a blob of type '{0}' length:{1}", new object[2]
			{
				mimeType,
				(value != null) ? value.Length : 0
			});
		}
		if (metaDocument.IsCurrentRoot)
		{
			artifacts.Add(new BinaryArtifactData(mimeType, value));
		}
	}

	public void Error(ParsingErrorCode errorCode, long internalErrorCode, string message)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		metaDocument.AddError(DocumentId, errorCode, internalErrorCode, message, fatal: false);
	}

	public void FatalError(ParsingErrorCode errorCode, long internalErrorCode, string message)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		metaDocument.AddError(DocumentId, errorCode, internalErrorCode, message, fatal: true);
	}

	public void ResetDocument(int nestedDepth)
	{
		Title = null;
		if (annotationWriter != null)
		{
			((IAnnotationStoreReader)annotationWriter).Close();
			annotationWriter = null;
		}
		contentField.ResetFieldAndAnnotations();
		metaDocument = new MetaDocument();
	}

	public void SessionAborted()
	{
		metaDocument.AddError(DocumentId, (ParsingErrorCode)10, 0L, "The parser component encountered and error and is failing to start any sandbox processes for the current session.", fatal: true);
	}

	private bool IsStringPropertyEncodingValid(string name, string value)
	{
		int length = value.Length;
		for (int i = 0; i < length; i++)
		{
			if (ParsingUtils.IsInvalidCodePoint(value, i))
			{
				ULS.SendTraceTag(24381568u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "{0} Property '{1}' in document '{2}' contains one or more invalid characters and won't be parsed.", new object[3] { "ContentHandler - ", name, DocumentId });
				return false;
			}
		}
		return true;
	}

	private static IUpdateableField CreateListField(ITypeDescriptor elementType)
	{
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)StringListType).CreateField();
		}
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)IntListType).CreateField();
		}
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)LongListType).CreateField();
		}
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.DoubleType)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)DoubleListType).CreateField();
		}
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.DateTimeType)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)DateTimeListType).CreateField();
		}
		if ((object)elementType == (AbstractTypeDescriptor)(object)BuiltInTypes.BooleanType)
		{
			return ((FieldImplDescriptorBase<ListType>)(object)BoolListType).CreateField();
		}
		return null;
	}

	private static void AddToTypedList<T>(IField listField, object value)
	{
		if (!(listField is IUpdateableListField<T> val))
		{
			return;
		}
		if (value.GetType() == typeof(T))
		{
			T val2 = (T)value;
			val.Add(val2);
		}
		else
		{
			if (!(value is IList<T> list))
			{
				return;
			}
			foreach (T item in list)
			{
				val.Add(item);
			}
		}
	}

	private static void AddToList(IField listField, ITypeDescriptor listType, object newProperty)
	{
		ITypeDescriptor val = listType.GenericArguments[0];
		if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType)
		{
			AddToTypedList<string>(listField, newProperty);
		}
		else if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.Int32Type)
		{
			AddToTypedList<int?>(listField, newProperty);
		}
		else if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.Int64Type)
		{
			AddToTypedList<long?>(listField, newProperty);
		}
		else if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.DoubleType)
		{
			AddToTypedList<double?>(listField, newProperty);
		}
		else if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.DateTimeType)
		{
			AddToTypedList<DateTime?>(listField, newProperty);
		}
		else if ((object)val == (AbstractTypeDescriptor)(object)BuiltInTypes.BooleanType)
		{
			AddToTypedList<bool?>(listField, newProperty);
		}
	}

	private static void ReadProperties(IEnumerable<KeyValuePair<string, object>> source, IUpdateableBucketField target, string prefix)
	{
		if (target == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> item in source)
		{
			if (item.Value == null)
			{
				continue;
			}
			string text = (string.IsNullOrEmpty(prefix) ? item.Key : (prefix + item.Key));
			object value = item.Value;
			Type type = value.GetType();
			int num = ((IBucketField)target).Position(text);
			if (num < 0)
			{
				ITypeDescriptor type2 = TypeRegistry.Singleton.GetType(type).Type;
				IUpdateableField val = FieldImplRegistry.Singleton.StandardImplementation(type2).CreateField();
				val.Value = value;
				target.AddImmutableField(text, (IField)(object)val, type2);
				continue;
			}
			ITypeDescriptor type3 = ((IBucketField)target).GetType(text);
			IField val2 = ((IBucketField)target)[num];
			if (type3 is ListType)
			{
				AddToList(val2, type3, value);
				continue;
			}
			IUpdateableField val3 = CreateListField(type3);
			AddToList((IField)(object)val3, (ITypeDescriptor)(object)BuiltInTypes.ListType(type3), val2.Value);
			AddToList((IField)(object)val3, (ITypeDescriptor)(object)BuiltInTypes.ListType(type3), value);
			target.SetImmutableField(text, (IField)(object)val3, (ITypeDescriptor)(object)BuiltInTypes.ListType(type3));
		}
	}

	public void GetProperties(IUpdateableBucketField propertiesField, string prefix)
	{
		ReadProperties(metaDocument.GetProperties(), propertiesField, prefix);
	}

	public void GetArtifacts(IUpdateableListField artifactListField)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4297734u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ContentHandler - Adding {0} artifacts", new object[1] { artifacts.Count });
		}
		BinaryArtifactData.AddArtifactsTo(artifacts, artifactListField);
	}

	public void GetEmbeddedProperties(IUpdateableListField propertiesField, string prefix)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		foreach (IDictionary<string, object> embeddedProperty in metaDocument.GetEmbeddedProperties())
		{
			IUpdateableBucketField val = (IUpdateableBucketField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.BucketType).CreateField();
			ReadProperties(embeddedProperty, val, prefix);
			propertiesField.Add((IField)(object)val);
		}
	}

	public IEnumerable<EvaluationException> GetErrors()
	{
		return metaDocument.GetErrors();
	}

	public IEnumerable<EvaluationException> GetEmbeddedErrors()
	{
		return metaDocument.GetEmbeddedErrors();
	}
}
