using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DisplayTemplateTransformer
{
	internal enum TransformState
	{
		HtmlBlock,
		LogicBlock,
		RenderExpression
	}

	internal enum TransformIndexType
	{
		NoTokenFound,
		ContentStart,
		ContentEnd,
		CodeBeginToken,
		CodeEndToken,
		RenderBeginToken,
		RenderEndToken
	}

	private const int IndexNotFound = -1;

	private static TransformIndexType[] tokenIndeces = new TransformIndexType[4]
	{
		TransformIndexType.CodeBeginToken,
		TransformIndexType.CodeEndToken,
		TransformIndexType.RenderBeginToken,
		TransformIndexType.RenderEndToken
	};

	private Dictionary<TransformIndexType, int> indexes;

	public TransformState PreviousState { get; set; }

	public TransformState CurrentState { get; set; }

	public TransformIndexType NextTokenType { get; set; }

	public string CurrentLine { get; set; }

	public uint CurrentLineNumber { get; set; }

	public XElement DivTagForTemplate { get; set; }

	public Dictionary<TransformIndexType, int> Indexes
	{
		get
		{
			if (indexes == null)
			{
				ResetIndexes();
			}
			return indexes;
		}
	}

	private uint ErrorLineNumber
	{
		get
		{
			uint num = CurrentLineNumber;
			if (DivTagForTemplate != null)
			{
				num = checked(num + (uint)DesignUtilities.GetXmlLineNumber(DivTagForTemplate));
			}
			return num;
		}
	}

	public DisplayTemplateTransformer(XElement divTagForTemplate)
	{
		CurrentState = (PreviousState = TransformState.HtmlBlock);
		CurrentLineNumber = 0u;
		DivTagForTemplate = divTagForTemplate;
	}

	public void Transform(StringBuilder templateScriptBuilder, string htmlToTransform, Encoding encoding)
	{
		CommonUtilities.ConfirmNotNull(templateScriptBuilder, "templateScriptBuilder");
		CommonUtilities.ConfirmNotNull(htmlToTransform, "htmlToTransform");
		CommonUtilities.ConfirmNotNull(encoding, "encoding");
		checked
		{
			using MemoryStream stream = new MemoryStream(encoding.GetBytes(htmlToTransform));
			using StreamReader streamReader = new StreamReader(stream);
			while (true)
			{
				string text = (CurrentLine = streamReader.ReadLine());
				if (text == null)
				{
					break;
				}
				ResetIndexes();
				ULS.SendTraceTag(1648864u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "DisplayTemplaterTransformer.Transform(): Processing line # {0} - '{1}'", ++CurrentLineNumber, CurrentLine);
				int num = -1;
				do
				{
					ProcessLineSegment();
					string text3 = CurrentLine.Substring(Indexes[TransformIndexType.ContentStart], Indexes[TransformIndexType.ContentEnd] - Indexes[TransformIndexType.ContentStart]);
					ULS.SendTraceTag(1648865u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "DisplayTemplaterTransformer.Transform(): Transforming line segment from index {0} to {1} with type {2}: '{3}'", Indexes[TransformIndexType.ContentStart], Indexes[TransformIndexType.ContentEnd], CurrentState.ToString(), text3);
					if (CurrentState == TransformState.LogicBlock && PreviousState == TransformState.HtmlBlock)
					{
						templateScriptBuilder.Append(");");
					}
					else if (CurrentState == TransformState.HtmlBlock && PreviousState == TransformState.LogicBlock)
					{
						templateScriptBuilder.Append("ms_outHtml.push(");
					}
					else if (CurrentState != TransformState.LogicBlock)
					{
						templateScriptBuilder.Append(",");
					}
					switch (CurrentState)
					{
					case TransformState.HtmlBlock:
						templateScriptBuilder.Append(string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { EscapeHtmlSegement(text3) }));
						break;
					case TransformState.RenderExpression:
					{
						string text4 = text3.Replace("<![CDATA[", string.Empty).Replace("]]>", string.Empty);
						if (num != -1 && CurrentLine.Substring(0, num).Trim().EndsWith("=\"", StringComparison.OrdinalIgnoreCase))
						{
							text4 = text4.Replace("&quot;", "\"");
						}
						templateScriptBuilder.Append(text4);
						break;
					}
					case TransformState.LogicBlock:
						templateScriptBuilder.Append(text3);
						break;
					}
					Indexes[TransformIndexType.ContentStart] = Indexes[TransformIndexType.ContentEnd];
					PreviousState = CurrentState;
					if (Indexes[TransformIndexType.ContentEnd] <= num)
					{
						throw new DesignException(Resources.GetFormattedString("HtmlDesignErrorSearchDisplayTemplateParseProgressException", GetCharacterIndexForDisplay(Indexes[TransformIndexType.ContentEnd]), ErrorLineNumber));
					}
					num = Indexes[TransformIndexType.ContentEnd];
				}
				while (Indexes[TransformIndexType.ContentEnd] < CurrentLine.Length);
				templateScriptBuilder.Append("\n");
			}
		}
	}

	private static string EscapeHtmlSegement(string segmentContent)
	{
		if (string.IsNullOrEmpty(segmentContent))
		{
			return segmentContent;
		}
		StringBuilder stringBuilder = new StringBuilder();
		char[] array = segmentContent.ToCharArray();
		foreach (char c in array)
		{
			long num = Convert.ToInt64(c);
			if (num < 127 && c != '\'')
			{
				stringBuilder.Append(c);
			}
			else if (c == '\'')
			{
				stringBuilder.Append("\\'");
			}
			else
			{
				stringBuilder.AppendFormat("&#{0};", num);
			}
		}
		return stringBuilder.ToString();
	}

	private void ResetIndexes()
	{
		if (indexes == null)
		{
			indexes = new Dictionary<TransformIndexType, int>(Enum.GetValues(typeof(TransformIndexType)).Length);
		}
		foreach (TransformIndexType value in Enum.GetValues(typeof(TransformIndexType)))
		{
			if (value == TransformIndexType.ContentStart)
			{
				indexes[value] = 0;
			}
			else
			{
				indexes[value] = -1;
			}
		}
	}

	private void FindLineTokenIndices()
	{
		Indexes[TransformIndexType.CodeBeginToken] = CurrentLine.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeBegin, Indexes[TransformIndexType.ContentStart], StringComparison.OrdinalIgnoreCase);
		Indexes[TransformIndexType.CodeEndToken] = CurrentLine.IndexOf(DisplayTemplateTokenSyntax.TokenLogicCodeEnd, Indexes[TransformIndexType.ContentStart], StringComparison.OrdinalIgnoreCase);
		Indexes[TransformIndexType.RenderBeginToken] = CurrentLine.IndexOf(DisplayTemplateTokenSyntax.TokenRenderExpressionBegin, Indexes[TransformIndexType.ContentStart], StringComparison.OrdinalIgnoreCase);
		Indexes[TransformIndexType.RenderEndToken] = CurrentLine.IndexOf(DisplayTemplateTokenSyntax.TokenRenderExpressionEnd, Indexes[TransformIndexType.ContentStart], StringComparison.OrdinalIgnoreCase);
		ULS.SendTraceTag(1648866u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "FindLineIndeces: Transform indeces for segment starting at {0} are: code begin token={1}; code end token={2}; render begin token={3}; render end token={4}", Indexes[TransformIndexType.ContentStart], Indexes[TransformIndexType.CodeBeginToken], Indexes[TransformIndexType.CodeEndToken], Indexes[TransformIndexType.RenderBeginToken], Indexes[TransformIndexType.RenderEndToken]);
	}

	private void ProcessLineSegment()
	{
		FindLineTokenIndices();
		FindSegmentTypeAndContent();
		switch (CurrentState)
		{
		case TransformState.HtmlBlock:
			ValidateHtmlBlock();
			break;
		case TransformState.LogicBlock:
			ValidateLogicBlock();
			break;
		case TransformState.RenderExpression:
			ValidateRenderingExpression();
			break;
		}
	}

	private void FindSegmentTypeAndContent()
	{
		bool flag = false;
		checked
		{
			switch (CurrentState)
			{
			case TransformState.HtmlBlock:
				if (Indexes[TransformIndexType.CodeBeginToken] == Indexes[TransformIndexType.ContentStart])
				{
					flag = true;
					PreviousState = CurrentState;
					CurrentState = TransformState.LogicBlock;
					Indexes[TransformIndexType.ContentStart] += DisplayTemplateTokenSyntax.TokenLogicCodeBegin.Length;
				}
				else if (Indexes[TransformIndexType.RenderBeginToken] == Indexes[TransformIndexType.ContentStart])
				{
					flag = true;
					PreviousState = CurrentState;
					CurrentState = TransformState.RenderExpression;
					Indexes[TransformIndexType.ContentStart] += DisplayTemplateTokenSyntax.TokenRenderExpressionBegin.Length;
				}
				break;
			case TransformState.LogicBlock:
				if (Indexes[TransformIndexType.CodeEndToken] == Indexes[TransformIndexType.ContentStart])
				{
					flag = true;
					PreviousState = CurrentState;
					CurrentState = TransformState.HtmlBlock;
					Indexes[TransformIndexType.ContentStart] += DisplayTemplateTokenSyntax.TokenLogicCodeEnd.Length;
				}
				break;
			case TransformState.RenderExpression:
				if (Indexes[TransformIndexType.RenderEndToken] == Indexes[TransformIndexType.ContentStart])
				{
					flag = true;
					PreviousState = CurrentState;
					CurrentState = TransformState.HtmlBlock;
					Indexes[TransformIndexType.ContentStart] += DisplayTemplateTokenSyntax.TokenRenderExpressionEnd.Length;
				}
				break;
			}
			if (flag)
			{
				ULS.SendTraceTag(1648867u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "FindNextSegmentAndTransitionState: State changed as a shortcut to {0} with segment content now starting at {1}", CurrentState.ToString(), Indexes[TransformIndexType.ContentStart]);
				FindLineTokenIndices();
			}
			FindNextTokenTypeAndContentEnd();
		}
	}

	private void FindNextTokenTypeAndContentEnd()
	{
		TransformIndexType nextTokenType = TransformIndexType.NoTokenFound;
		Dictionary<int, TransformIndexType> dictionary = new Dictionary<int, TransformIndexType>(tokenIndeces.Length);
		TransformIndexType[] array = tokenIndeces;
		foreach (TransformIndexType transformIndexType in array)
		{
			if (!dictionary.ContainsKey(Indexes[transformIndexType]))
			{
				dictionary.Add(Indexes[transformIndexType], transformIndexType);
			}
		}
		SortedSet<int> sortedSet = new SortedSet<int>(dictionary.Keys);
		if (sortedSet.Count > 1)
		{
			int num = sortedSet.First((int number) => number > -1);
			nextTokenType = dictionary[num];
			Indexes[TransformIndexType.ContentEnd] = num;
		}
		else
		{
			Indexes[TransformIndexType.ContentEnd] = CurrentLine.Length;
		}
		NextTokenType = nextTokenType;
	}

	private void ValidateHtmlBlock()
	{
		switch (NextTokenType)
		{
		case TransformIndexType.CodeEndToken:
			ThrowParseException(DisplayTemplateTokenSyntax.TokenLogicCodeEnd, DisplayTemplateTokenSyntax.TokenLogicCodeBegin, Indexes[TransformIndexType.ContentEnd]);
			break;
		case TransformIndexType.RenderEndToken:
			ThrowParseException(DisplayTemplateTokenSyntax.TokenRenderExpressionEnd, DisplayTemplateTokenSyntax.TokenRenderExpressionBegin, Indexes[TransformIndexType.ContentEnd]);
			break;
		case TransformIndexType.RenderBeginToken:
			break;
		}
	}

	private void ValidateLogicBlock()
	{
		string text = null;
		switch (NextTokenType)
		{
		case TransformIndexType.CodeBeginToken:
			text = DisplayTemplateTokenSyntax.TokenLogicCodeBegin;
			break;
		case TransformIndexType.RenderBeginToken:
			text = DisplayTemplateTokenSyntax.TokenRenderExpressionBegin;
			break;
		case TransformIndexType.RenderEndToken:
			text = DisplayTemplateTokenSyntax.TokenRenderExpressionEnd;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ThrowParseException(text, DisplayTemplateTokenSyntax.TokenLogicCodeEnd, Indexes[TransformIndexType.ContentEnd]);
		}
	}

	private void ValidateRenderingExpression()
	{
		if (NextTokenType != TransformIndexType.RenderEndToken)
		{
			ThrowParseException(DisplayTemplateTokenSyntax.TokenRenderExpressionBegin, DisplayTemplateTokenSyntax.TokenRenderExpressionEnd, Indexes[TransformIndexType.ContentStart]);
		}
	}

	private void ThrowParseException(string tokenValue, string matchingTokenValue, int characterIndex)
	{
		throw new DesignException(Resources.GetFormattedString("HtmlDesignErrorSearchDisplayTemplateParseDetailedException", tokenValue, matchingTokenValue, GetCharacterIndexForDisplay(characterIndex), ErrorLineNumber));
	}

	private static int GetCharacterIndexForDisplay(int zeroBasedIndexValue)
	{
		return checked(Math.Max(0, zeroBasedIndexValue) + 1);
	}
}
