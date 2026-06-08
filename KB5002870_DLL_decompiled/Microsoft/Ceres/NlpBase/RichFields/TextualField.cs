using System;
using System.IO;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.Textual;
using Microsoft.Ceres.NlpBase.RichTypes.Textual.BackingMechanisms;

namespace Microsoft.Ceres.NlpBase.RichFields;

public sealed class TextualField : IUpdateableTextualField, IUpdateableField, ITextualField, IAnnotatableField, IField, ISizeEstimable, IContentReaderCursorField, ITextualSerializers, IDisposable
{
	private TextualObject textual;

	private bool disposed;

	internal ITextualFieldBackingMechanism BackingMechanism => textual.BackingMechanism;

	public IAnnotationStore AnnotationStore
	{
		get
		{
			if (!IsNull())
			{
				return textual.AnnotationStore;
			}
			return null;
		}
	}

	public int Id => textual.Id;

	public long ContentSize
	{
		get
		{
			if (!IsNull())
			{
				return textual.ContentSize;
			}
			return 0L;
		}
	}

	public string ReferenceId => ToString();

	public TextualObject TextualValue
	{
		get
		{
			return textual;
		}
		set
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected O, but got Unknown
			if (IsNull())
			{
				textual = new TextualObject(value);
			}
			else if (value == null)
			{
				textual = null;
			}
			else
			{
				textual.CopyTextualObject(value, (CopyMode)0);
			}
		}
	}

	public object Value
	{
		get
		{
			if (!IsNull())
			{
				return textual;
			}
			return null;
		}
		set
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (value == null)
			{
				textual = null;
				return;
			}
			TextualObject val = (TextualObject)((value is TextualObject) ? value : null);
			if (val != null)
			{
				textual = val;
				return;
			}
			throw new SchemaException("Invalid value for TextualField: " + value.GetType().FullName);
		}
	}

	public long SizeEstimate
	{
		get
		{
			long num = 24L;
			if (IsNull())
			{
				return num;
			}
			return num + textual.SizeEstimate;
		}
	}

	public SeekableTextReader ContentReader
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (IsNull())
			{
				return (SeekableTextReader)new SeekableStringReader(string.Empty);
			}
			return textual.BackingMechanism.CreateTextReader();
		}
	}

	public TextualField()
		: this(new TextualObject())
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	//IL_000b: Expected O, but got Unknown


	private TextualField(TextualObject textualObject)
	{
		textual = textualObject;
	}

	public TextualField(string content)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (content != null)
		{
			textual = new TextualObject(content);
		}
	}

	public void BranchAnnotations()
	{
		textual.BranchAnnotations();
	}

	public void MergeAnnotations(IAnnotationStore[] stores)
	{
		textual.MergeAnnotations(stores);
	}

	public string Read(long startPos, long endPos)
	{
		Range val = default(Range);
		((Range)(ref val))._002Ector(startPos, endPos);
		if (textual == null || textual.BackingMechanism == null)
		{
			return null;
		}
		return textual.BackingMechanism.Substring(((Range)(ref val)).Start, ((Range)(ref val)).End);
	}

	public bool IsSealed()
	{
		if (textual == null)
		{
			return true;
		}
		return textual.IsSealed;
	}

	public SeekableTextReader GetContentReader(long start, long endpoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		if (IsNull())
		{
			return (SeekableTextReader)new SeekableStringReader(string.Empty);
		}
		Range val = default(Range);
		((Range)(ref val))._002Ector(start, endpoint);
		return textual.BackingMechanism.CreateTextReader(((Range)(ref val)).Start, ((Range)(ref val)).End);
	}

	public void ResetFieldAndAnnotations(string content)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (content == null)
		{
			textual = null;
		}
		else
		{
			textual = new TextualObject(content);
		}
	}

	public void ResetFieldAndAnnotations()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		textual = new TextualObject();
	}

	public void Append(string text)
	{
		if (IsNull())
		{
			throw new InvalidOperationException("It's not possible to append text to a null Textual field.");
		}
		textual.Append(text);
	}

	public void Concat(ITextualField field)
	{
		if (field != null && field.TextualValue != null)
		{
			if (IsNull())
			{
				textual = field.TextualValue;
			}
			else
			{
				textual.Concat(field.TextualValue);
			}
		}
	}

	public void Seal()
	{
		textual.Seal();
	}

	public string GetProperty(string propertyName)
	{
		return textual.GetProperty(propertyName);
	}

	public void SetProperty(string propertyName, string value, bool overWrite = true)
	{
		textual.SetProperty(propertyName, value, overWrite);
	}

	public void UpdateFrom(IField other)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (other == null)
		{
			textual = null;
			return;
		}
		if (!(other is TextualField textualField))
		{
			throw new SchemaException($"TextualField cannot be updated from {((object)other).GetType()}.");
		}
		if (textualField.IsNull())
		{
			textual = null;
		}
		else if (IsNull())
		{
			textual = new TextualObject(textualField.textual);
		}
		else
		{
			textual.CopyTextualObject(textualField.textual, (CopyMode)0);
		}
	}

	public void UpdateForOutput(IField other)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (other == null)
		{
			textual = null;
			return;
		}
		if (!(other is TextualField textualField))
		{
			throw new SchemaException($"TextualField cannot be updated from {((object)other).GetType()}.");
		}
		if (textualField.IsNull())
		{
			textual = null;
			return;
		}
		if (IsNull())
		{
			textual = new TextualObject();
		}
		textual.CopyTextualObject(textualField.textual, (CopyMode)2);
	}

	public IUpdateableField Duplicate()
	{
		if (!IsSealed())
		{
			throw new InvalidOperationException("It is not allowed to copy from an unsealed textual field.");
		}
		return (IUpdateableField)(object)new TextualField(textual);
	}

	public bool IsNull()
	{
		if (textual != null)
		{
			return textual.BackingMechanism == null;
		}
		return true;
	}

	public int CompareField(IField fieldToCompare)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(fieldToCompare))
		{
			if (!IsNull())
			{
				return 1;
			}
			return 0;
		}
		ITextualField val = (ITextualField)(object)((fieldToCompare is ITextualField) ? fieldToCompare : null);
		if (val == null)
		{
			throw new SchemaException("Not a TextualField");
		}
		return TextualType.CompareFields((ITextualField)(object)this, val);
	}

	public void Serializer(BinaryWriter writer)
	{
		if (textual == null)
		{
			writer.Write(value: false);
			return;
		}
		writer.Write(value: true);
		textual.Serializer(writer);
	}

	public void Deserializer(BinaryReader reader)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (reader.ReadBoolean())
		{
			textual = new TextualObject();
			textual.Deserializer(reader);
		}
	}

	public void Serializer(DataBuffer buffer)
	{
		if (textual == null)
		{
			buffer.PutBoolean(false);
			return;
		}
		buffer.PutBoolean(true);
		textual.Serializer(buffer);
	}

	public void Deserializer(DataBuffer buffer)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (buffer.GetBoolean())
		{
			textual = new TextualObject();
			textual.Deserializer(buffer);
		}
	}

	public int SizeComputer()
	{
		if (IsNull())
		{
			return 0;
		}
		return textual.SizeComputer();
	}

	public override bool Equals(object obj)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (this == obj)
		{
			return true;
		}
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		return CompareField((IField)obj) == 0;
	}

	public override int GetHashCode()
	{
		if (!IsNull())
		{
			return ((object)textual.BackingMechanism).GetHashCode() + ((object)textual.AnnotationStore).GetHashCode();
		}
		return 0;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				((TextReader)(object)ContentReader).Dispose();
			}
			disposed = true;
		}
	}

	public override string ToString()
	{
		if (IsNull())
		{
			return "null";
		}
		return textual.BackingMechanism.Value;
	}

	internal void CopyField(ITextualField otherField)
	{
		if (otherField is TextualField textualField)
		{
			textual.CopyTextualObject(textualField.textual, (CopyMode)1);
		}
	}

	public void MakeDeepCopy(IField otherField)
	{
		if (otherField is TextualField textualField)
		{
			textual.CopyTextualObject(textualField.textual, (CopyMode)3);
		}
	}

	internal void CopyField(TextualField otherField, CopyMode mode)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (otherField.IsNull())
		{
			textual = null;
		}
		else
		{
			textual.CopyTextualObject(otherField.textual, mode);
		}
	}
}
