using System;
using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.OpcSchema;
using Cobalt.Serialization;
using Cobalt.SerializationElements.PluggableSchemaRootObjectNode;

namespace Cobalt;

public class PluggableSchemaRootObjectNode : AdvancedObjectNode, IStreamObjectRoot
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ObjectSerializationElement),
		1
	} };

	private PluggableSchemaId _schemaId;

	private PluggableSchemaHandler _handler;

	public PluggableSchemaId PluggableSchemaId => _schemaId;

	public override ClassIdTable OnDefineChildClassIdTable
	{
		get
		{
			if (Handler == null)
			{
				return null;
			}
			return Handler.OnDefineChildClassIdTable;
		}
	}

	public PluggableSchemaHandler Handler
	{
		get
		{
			EnsureLoaded();
			if (_handler == null)
			{
				EnsureHandler();
			}
			return _handler;
		}
	}

	public PluggableSchemaRootObjectNode(ObjectId objectId)
		: base(objectId)
	{
		SetDelayLoad();
	}

	private PluggableSchemaHandler CreateHandler(PluggableSchemaId schemaId)
	{
		return schemaId switch
		{
			PluggableSchemaId.SimpleBlob => new SimpleBlobPluggableSchemaHandler(this), 
			PluggableSchemaId.OpcSchema => new OpcSchemaHandler(this), 
			_ => throw new ErrorExceptionTag(23660423u, ErrorValue.FdaSchemaInvalid, "Unknown schema id"), 
		};
	}

	public void EnsureSchema(PluggableSchemaId schemaId)
	{
		if (PluggableSchemaId != schemaId)
		{
			RemoveSchema();
			if (schemaId != PluggableSchemaId.Nil)
			{
				SetSchema(schemaId);
			}
		}
	}

	public void SetSchema(PluggableSchemaId schemaId)
	{
		if (_schemaId != PluggableSchemaId.Nil)
		{
			throw new InvalidOperationException("Existing schema present");
		}
		_schemaId = schemaId;
		SetDirty();
	}

	public void RemoveSchema()
	{
		_schemaId = PluggableSchemaId.Nil;
		_handler = null;
		DisconnectChildren();
		SetDirty();
	}

	public Bytes GetBytesForRead()
	{
		return Handler.GetBytesForRead();
	}

	public Atom GetAtomForRead()
	{
		return Handler.GetAtomForRead();
	}

	public Bytes GetEncodedBytesForRead(out EncodingType encodingType)
	{
		return Handler.GetEncodedBytesForRead(out encodingType);
	}

	public Atom GetEncodedAtomForRead(out EncodingType encodingType)
	{
		return Handler.GetEncodedAtomForRead(out encodingType);
	}

	public TranscodingResult SetStreamData(Bytes data, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil)
	{
		return SetEncodedStreamData(data, EncodingType.Plain, schemaIdAvoid);
	}

	public TranscodingResult SetEncodedStreamData(Bytes encodedData, EncodingType currentEncoding, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil)
	{
		return SetEncodedStreamData(encodedData, currentEncoding, currentEncoding, schemaIdAvoid);
	}

	public TranscodingResult SetEncodedStreamData(Bytes data, EncodingType currentEncodingType, EncodingType desiredEncodingType, PluggableSchemaId schemaIdAvoid = PluggableSchemaId.Nil)
	{
		TranscodingResult result = default(TranscodingResult);
		bool flag = false;
		PluggableSchemaHandler.AnalysisResult analysisResult = ((Handler != null) ? Handler.AnalyzeStreamData(data) : PluggableSchemaHandler.AnalysisResult.No);
		if (Handler == null || analysisResult == PluggableSchemaHandler.AnalysisResult.No)
		{
			EnsureSchema(PluggableSchemaHandler.FindSchemaHandler(data, schemaIdAvoid));
		}
		else
		{
			try
			{
				result = Handler.SetEncodedStreamData(data, currentEncodingType, desiredEncodingType);
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
				EnsureSchema(PluggableSchemaHandler.FindSchemaHandler(data, schemaIdAvoid));
			}
		}
		if (flag)
		{
			return result;
		}
		try
		{
			return Handler.SetEncodedStreamData(data, currentEncodingType, desiredEncodingType);
		}
		catch (Exception)
		{
			throw new ErrorExceptionTag(23660424u, ErrorValue.InternalImplementationFailure32, "Analyze data failed");
		}
	}

	public Bytes GetBytesForWrite()
	{
		EnsureLoaded();
		return Handler.GetBytesForWrite();
	}

	public void EnsureValidBeforeCommit()
	{
		EnsureLoaded();
		Handler.EnsureValidBeforeCommit();
	}

	public PluggableSchemaHandler.AnalysisResult AnalyzeData(Bytes data)
	{
		EnsureLoaded();
		throw new NotImplementedException();
	}

	protected override void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ObjectSerializationElement objectSerializationElement = null;
			foreach (SerializationElement element in elements)
			{
				if (element is ObjectSerializationElement objectSerializationElement2)
				{
					if (objectSerializationElement != null)
					{
						throw new ErrorExceptionTag(23660425u, ErrorValue.FdaSchemaInvalid);
					}
					objectSerializationElement = objectSerializationElement2;
					if (_schemaId != (PluggableSchemaId)checked((int)objectSerializationElement.SchemaId))
					{
						_schemaId = (PluggableSchemaId)checked((int)objectSerializationElement.SchemaId);
						_handler = null;
					}
					EnsureHandler();
					if (_handler != null)
					{
						_handler.OnLoadHandlerData(objectSerializationElement.Children);
					}
				}
			}
			if (objectSerializationElement == null)
			{
				throw new ErrorExceptionTag(23660426u, ErrorValue.FdaSchemaInvalid);
			}
		}
	}

	protected override void OnDerivedSave(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
			objectSerializationElement.SchemaId = checked((ulong)_schemaId);
			ObjectSerializationElement element = objectSerializationElement;
			serializationWriter.WriteStart(element);
			EnsureHandler();
			if (_handler != null)
			{
				_handler.OnSaveHandlerData(serializationWriter);
			}
			serializationWriter.WriteEnd(element);
		}
	}

	private void EnsureHandler()
	{
		if (_handler == null && _schemaId != PluggableSchemaId.Nil)
		{
			_handler = CreateHandler(_schemaId);
		}
	}
}
