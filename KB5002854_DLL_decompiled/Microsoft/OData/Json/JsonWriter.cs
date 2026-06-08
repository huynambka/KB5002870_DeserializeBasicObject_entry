using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Json;

[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "This class does not own the underlying stream/writer and thus should never dispose it.")]
internal sealed class JsonWriter : IJsonWriter
{
	internal enum ScopeType
	{
		Array,
		Object,
		Padding
	}

	private sealed class Scope
	{
		private readonly ScopeType type;

		public string StartString { get; private set; }

		public string EndString { get; private set; }

		public int ObjectCount { get; set; }

		public ScopeType Type => type;

		public Scope(ScopeType type)
		{
			this.type = type;
			switch (type)
			{
			case ScopeType.Array:
				StartString = "[";
				EndString = "]";
				break;
			case ScopeType.Object:
				StartString = "{";
				EndString = "}";
				break;
			case ScopeType.Padding:
				StartString = "(";
				EndString = ")";
				break;
			}
		}
	}

	private readonly TextWriterWrapper writer;

	private readonly Stack<Scope> scopes;

	private readonly bool isIeee754Compatible;

	internal JsonWriter(TextWriter writer, bool isIeee754Compatible)
	{
		this.writer = new NonIndentedTextWriter(writer);
		scopes = new Stack<Scope>();
		this.isIeee754Compatible = isIeee754Compatible;
	}

	public void StartPaddingFunctionScope()
	{
		StartScope(ScopeType.Padding);
	}

	public void EndPaddingFunctionScope()
	{
		writer.WriteLine();
		writer.DecreaseIndentation();
		Scope scope = scopes.Pop();
		writer.Write(scope.EndString);
	}

	public void StartObjectScope()
	{
		StartScope(ScopeType.Object);
	}

	public void EndObjectScope()
	{
		writer.WriteLine();
		writer.DecreaseIndentation();
		Scope scope = scopes.Pop();
		writer.Write(scope.EndString);
	}

	public void StartArrayScope()
	{
		StartScope(ScopeType.Array);
	}

	public void EndArrayScope()
	{
		writer.WriteLine();
		writer.DecreaseIndentation();
		Scope scope = scopes.Pop();
		writer.Write(scope.EndString);
	}

	public void WriteName(string name)
	{
		Scope scope = scopes.Peek();
		if (scope.ObjectCount != 0)
		{
			writer.Write(",");
		}
		scope.ObjectCount++;
		JsonValueUtils.WriteEscapedJsonString(writer, name);
		writer.Write(":");
	}

	public void WritePaddingFunctionName(string functionName)
	{
		writer.Write(functionName);
	}

	public void WriteValue(bool value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(int value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(float value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(short value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(long value)
	{
		WriteValueSeparator();
		if (isIeee754Compatible)
		{
			JsonValueUtils.WriteValue(writer, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			JsonValueUtils.WriteValue(writer, value);
		}
	}

	public void WriteValue(double value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(Guid value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(decimal value)
	{
		WriteValueSeparator();
		if (isIeee754Compatible)
		{
			JsonValueUtils.WriteValue(writer, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			JsonValueUtils.WriteValue(writer, value);
		}
	}

	public void WriteValue(DateTimeOffset value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value, ODataJsonDateTimeFormat.ISO8601DateTime);
	}

	public void WriteValue(TimeSpan value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(TimeOfDay value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(Date value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(byte value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(sbyte value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(string value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteValue(byte[] value)
	{
		WriteValueSeparator();
		JsonValueUtils.WriteValue(writer, value);
	}

	public void WriteRawValue(string rawValue)
	{
		WriteValueSeparator();
		writer.Write(rawValue);
	}

	public void Flush()
	{
		writer.Flush();
	}

	private void WriteValueSeparator()
	{
		if (scopes.Count == 0)
		{
			return;
		}
		Scope scope = scopes.Peek();
		if (scope.Type == ScopeType.Array)
		{
			if (scope.ObjectCount != 0)
			{
				writer.Write(",");
			}
			scope.ObjectCount++;
		}
	}

	private void StartScope(ScopeType type)
	{
		if (scopes.Count != 0 && scopes.Peek().Type != ScopeType.Padding)
		{
			Scope scope = scopes.Peek();
			if (scope.Type == ScopeType.Array && scope.ObjectCount != 0)
			{
				writer.Write(",");
			}
			scope.ObjectCount++;
		}
		Scope scope2 = new Scope(type);
		scopes.Push(scope2);
		writer.Write(scope2.StartString);
		writer.IncreaseIndentation();
		writer.WriteLine();
	}
}
