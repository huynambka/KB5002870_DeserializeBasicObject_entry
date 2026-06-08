using System.Collections.Generic;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData.Json;

internal class BufferingJsonReader : IJsonReader
{
	protected internal sealed class BufferedNode
	{
		private readonly JsonNodeType nodeType;

		private readonly object nodeValue;

		internal JsonNodeType NodeType => nodeType;

		internal object Value => nodeValue;

		internal BufferedNode Previous { get; set; }

		internal BufferedNode Next { get; set; }

		internal BufferedNode(JsonNodeType nodeType, object value)
		{
			this.nodeType = nodeType;
			nodeValue = value;
			Previous = this;
			Next = this;
		}
	}

	protected BufferedNode bufferedNodesHead;

	protected BufferedNode currentBufferedNode;

	private readonly IJsonReader innerReader;

	private readonly int maxInnerErrorDepth;

	private readonly string inStreamErrorPropertyName;

	private bool isBuffering;

	private bool removeOnNextRead;

	private bool parsingInStreamError;

	private bool disableInStreamErrorDetection;

	public JsonNodeType NodeType
	{
		get
		{
			if (bufferedNodesHead != null)
			{
				if (isBuffering)
				{
					return currentBufferedNode.NodeType;
				}
				return bufferedNodesHead.NodeType;
			}
			return innerReader.NodeType;
		}
	}

	public object Value
	{
		get
		{
			if (bufferedNodesHead != null)
			{
				if (isBuffering)
				{
					return currentBufferedNode.Value;
				}
				return bufferedNodesHead.Value;
			}
			return innerReader.Value;
		}
	}

	public bool IsIeee754Compatible => innerReader.IsIeee754Compatible;

	internal bool DisableInStreamErrorDetection
	{
		get
		{
			return disableInStreamErrorDetection;
		}
		set
		{
			disableInStreamErrorDetection = value;
		}
	}

	internal bool IsBuffering => isBuffering;

	internal BufferingJsonReader(IJsonReader innerReader, string inStreamErrorPropertyName, int maxInnerErrorDepth)
	{
		this.innerReader = innerReader;
		this.inStreamErrorPropertyName = inStreamErrorPropertyName;
		this.maxInnerErrorDepth = maxInnerErrorDepth;
		bufferedNodesHead = null;
		currentBufferedNode = null;
	}

	public bool Read()
	{
		return ReadInternal();
	}

	internal void StartBuffering()
	{
		if (bufferedNodesHead == null)
		{
			bufferedNodesHead = new BufferedNode(innerReader.NodeType, innerReader.Value);
		}
		else
		{
			removeOnNextRead = false;
		}
		if (currentBufferedNode == null)
		{
			currentBufferedNode = bufferedNodesHead;
		}
		isBuffering = true;
	}

	internal object BookmarkCurrentPosition()
	{
		return currentBufferedNode;
	}

	internal void MoveToBookmark(object bookmark)
	{
		BufferedNode bufferedNode = bookmark as BufferedNode;
		currentBufferedNode = bufferedNode;
	}

	internal void StopBuffering()
	{
		isBuffering = false;
		removeOnNextRead = true;
		currentBufferedNode = null;
	}

	internal bool StartBufferingAndTryToReadInStreamErrorPropertyValue(out ODataError error)
	{
		error = null;
		StartBuffering();
		parsingInStreamError = true;
		try
		{
			return TryReadInStreamErrorPropertyValue(out error);
		}
		finally
		{
			StopBuffering();
			parsingInStreamError = false;
		}
	}

	protected bool ReadInternal()
	{
		if (removeOnNextRead)
		{
			RemoveFirstNodeInBuffer();
			removeOnNextRead = false;
		}
		bool result;
		if (isBuffering)
		{
			if (currentBufferedNode.Next != bufferedNodesHead)
			{
				currentBufferedNode = currentBufferedNode.Next;
				result = true;
			}
			else if (parsingInStreamError)
			{
				result = innerReader.Read();
				BufferedNode bufferedNode = new BufferedNode(innerReader.NodeType, innerReader.Value);
				bufferedNode.Previous = bufferedNodesHead.Previous;
				bufferedNode.Next = bufferedNodesHead;
				bufferedNodesHead.Previous.Next = bufferedNode;
				bufferedNodesHead.Previous = bufferedNode;
				currentBufferedNode = bufferedNode;
			}
			else
			{
				result = ReadNextAndCheckForInStreamError();
			}
		}
		else if (bufferedNodesHead == null)
		{
			result = (parsingInStreamError ? innerReader.Read() : ReadNextAndCheckForInStreamError());
		}
		else
		{
			result = bufferedNodesHead.NodeType != JsonNodeType.EndOfInput;
			removeOnNextRead = true;
		}
		return result;
	}

	protected virtual void ProcessObjectValue()
	{
		ODataError error = null;
		if (DisableInStreamErrorDetection)
		{
			return;
		}
		ReadInternal();
		bool flag = false;
		while (currentBufferedNode.NodeType == JsonNodeType.Property)
		{
			string strB = (string)currentBufferedNode.Value;
			if (string.CompareOrdinal(inStreamErrorPropertyName, strB) != 0 || flag)
			{
				return;
			}
			flag = true;
			ReadInternal();
			if (!TryReadInStreamErrorPropertyValue(out error))
			{
				return;
			}
		}
		if (flag)
		{
			throw new ODataErrorException(error);
		}
	}

	private bool ReadNextAndCheckForInStreamError()
	{
		parsingInStreamError = true;
		try
		{
			bool result = ReadInternal();
			if (innerReader.NodeType == JsonNodeType.StartObject)
			{
				bool flag = isBuffering;
				BufferedNode bufferedNode = null;
				if (isBuffering)
				{
					bufferedNode = currentBufferedNode;
				}
				else
				{
					StartBuffering();
				}
				ProcessObjectValue();
				if (flag)
				{
					currentBufferedNode = bufferedNode;
				}
				else
				{
					StopBuffering();
				}
			}
			return result;
		}
		finally
		{
			parsingInStreamError = false;
		}
	}

	private bool TryReadInStreamErrorPropertyValue(out ODataError error)
	{
		error = null;
		if (currentBufferedNode.NodeType != JsonNodeType.StartObject)
		{
			return false;
		}
		ReadInternal();
		error = new ODataError();
		ODataJsonLightReaderUtils.ErrorPropertyBitMask propertiesFoundBitField = ODataJsonLightReaderUtils.ErrorPropertyBitMask.None;
		while (currentBufferedNode.NodeType == JsonNodeType.Property)
		{
			switch ((string)currentBufferedNode.Value)
			{
			case "code":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Code))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue))
				{
					error.ErrorCode = stringValue;
					break;
				}
				return false;
			}
			case "message":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Message))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue3))
				{
					error.Message = stringValue3;
					break;
				}
				return false;
			}
			case "target":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Target))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue2))
				{
					error.Target = stringValue2;
					break;
				}
				return false;
			}
			case "details":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Details))
				{
					return false;
				}
				if (!TryReadErrorDetailsPropertyValue(out var details))
				{
					return false;
				}
				error.Details = details;
				break;
			}
			case "innererror":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.InnerError))
				{
					return false;
				}
				if (!TryReadInnerErrorPropertyValue(out var innerError, 0))
				{
					return false;
				}
				error.InnerError = innerError;
				break;
			}
			default:
				return false;
			}
			ReadInternal();
		}
		ReadInternal();
		return propertiesFoundBitField != ODataJsonLightReaderUtils.ErrorPropertyBitMask.None;
	}

	private bool TryReadErrorDetailsPropertyValue(out ICollection<ODataErrorDetail> details)
	{
		ReadInternal();
		if (currentBufferedNode.NodeType != JsonNodeType.StartArray)
		{
			details = null;
			return false;
		}
		ReadInternal();
		details = new List<ODataErrorDetail>();
		if (TryReadErrorDetail(out var detail))
		{
			details.Add(detail);
		}
		ReadInternal();
		return true;
	}

	private bool TryReadErrorDetail(out ODataErrorDetail detail)
	{
		if (currentBufferedNode.NodeType != JsonNodeType.StartObject)
		{
			detail = null;
			return false;
		}
		ReadInternal();
		detail = new ODataErrorDetail();
		ODataJsonLightReaderUtils.ErrorPropertyBitMask propertiesFoundBitField = ODataJsonLightReaderUtils.ErrorPropertyBitMask.None;
		while (currentBufferedNode.NodeType == JsonNodeType.Property)
		{
			switch ((string)currentBufferedNode.Value)
			{
			case "code":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Code))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue3))
				{
					detail.ErrorCode = stringValue3;
					break;
				}
				return false;
			}
			case "target":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.Target))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue2))
				{
					detail.Target = stringValue2;
					break;
				}
				return false;
			}
			case "message":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.MessageValue))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue))
				{
					detail.Message = stringValue;
					break;
				}
				return false;
			}
			default:
				SkipValueInternal();
				break;
			}
			ReadInternal();
		}
		return true;
	}

	private bool TryReadInnerErrorPropertyValue(out ODataInnerError innerError, int recursionDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, maxInnerErrorDepth);
		ReadInternal();
		if (currentBufferedNode.NodeType != JsonNodeType.StartObject)
		{
			innerError = null;
			return false;
		}
		ReadInternal();
		innerError = new ODataInnerError();
		ODataJsonLightReaderUtils.ErrorPropertyBitMask propertiesFoundBitField = ODataJsonLightReaderUtils.ErrorPropertyBitMask.None;
		while (currentBufferedNode.NodeType == JsonNodeType.Property)
		{
			switch ((string)currentBufferedNode.Value)
			{
			case "message":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.MessageValue))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue))
				{
					innerError.Message = stringValue;
					break;
				}
				return false;
			}
			case "type":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.TypeName))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue3))
				{
					innerError.TypeName = stringValue3;
					break;
				}
				return false;
			}
			case "stacktrace":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.StackTrace))
				{
					return false;
				}
				if (TryReadErrorStringPropertyValue(out var stringValue2))
				{
					innerError.StackTrace = stringValue2;
					break;
				}
				return false;
			}
			case "internalexception":
			{
				if (!ODataJsonLightReaderUtils.ErrorPropertyNotFound(ref propertiesFoundBitField, ODataJsonLightReaderUtils.ErrorPropertyBitMask.InnerError))
				{
					return false;
				}
				if (TryReadInnerErrorPropertyValue(out var innerError2, recursionDepth))
				{
					innerError.InnerError = innerError2;
					break;
				}
				return false;
			}
			default:
				SkipValueInternal();
				break;
			}
			ReadInternal();
		}
		return true;
	}

	private bool TryReadErrorStringPropertyValue(out string stringValue)
	{
		ReadInternal();
		stringValue = currentBufferedNode.Value as string;
		if (currentBufferedNode.NodeType == JsonNodeType.PrimitiveValue)
		{
			if (currentBufferedNode.Value != null)
			{
				return stringValue != null;
			}
			return true;
		}
		return false;
	}

	private void SkipValueInternal()
	{
		int num = 0;
		do
		{
			switch (currentBufferedNode.NodeType)
			{
			case JsonNodeType.StartObject:
			case JsonNodeType.StartArray:
				num++;
				break;
			case JsonNodeType.EndObject:
			case JsonNodeType.EndArray:
				num--;
				break;
			}
			ReadInternal();
		}
		while (num > 0);
	}

	private void RemoveFirstNodeInBuffer()
	{
		if (bufferedNodesHead.Next == bufferedNodesHead)
		{
			bufferedNodesHead = null;
			return;
		}
		bufferedNodesHead.Previous.Next = bufferedNodesHead.Next;
		bufferedNodesHead.Next.Previous = bufferedNodesHead.Previous;
		bufferedNodesHead = bufferedNodesHead.Next;
	}
}
