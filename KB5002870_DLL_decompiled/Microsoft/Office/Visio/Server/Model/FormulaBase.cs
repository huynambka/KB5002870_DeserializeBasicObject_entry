using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class FormulaBase
{
	internal static IFormulaProvider Provider;

	private FormulaBuffer buffer;

	public FormulaType FormulaType
	{
		get
		{
			return buffer.FormulaType;
		}
		set
		{
			buffer.FormulaType = value;
		}
	}

	public IEnumerator<FormulaToken> Tokens => Buffer.GetTokens();

	internal FormulaBuffer Buffer => buffer;

	internal FormulaToken FirstToken => buffer.GetToken(FormulaBuffer.FirstTokenPosition);

	protected FormulaBase(FormulaBuffer buffer)
	{
		this.buffer = buffer;
	}

	protected FormulaBase(FormulaType formulaType, ISerializableToken firstToken)
	{
		buffer.FormulaType = formulaType;
		buffer.AppendToken(firstToken, dynamicCapacity: false);
	}

	protected FormulaBase(ISerializableToken firstToken)
	{
		buffer.FormulaType = FormulaType.Generic;
		buffer.AppendToken(firstToken, dynamicCapacity: false);
	}

	protected FormulaBase()
	{
		buffer.FormulaType = FormulaType.Empty;
	}

	public static FormulaBase FromBuffer(FormulaBuffer buffer)
	{
		return Provider.FromBuffer(buffer);
	}

	public static FormulaBase TryParse(string text, EntryContext context)
	{
		return Provider.TryParse(text, context);
	}

	public static FormulaToken Evaluate(string text, EntryContext context)
	{
		FormulaBase formulaBase = TryParse(text, context);
		if (formulaBase != null)
		{
			return formulaBase.Evaluate(context);
		}
		return ErrorToken.Value;
	}

	public void ReplaceTokensLeft(BufferPosition position, ISerializableToken token)
	{
		buffer.ReplaceTokensLeft(position, token);
	}

	public abstract FormulaToken Evaluate(EntryContext context);

	public abstract void IteratePredecessors(Action<PropertyRef> action, EntryContext context);
}
