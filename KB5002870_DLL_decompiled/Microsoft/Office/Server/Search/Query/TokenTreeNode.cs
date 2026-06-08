using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal class TokenTreeNode
{
	public enum TokenTypes
	{
		Word,
		CompoundWord,
		AltWord,
		Segment,
		InflectionalForm
	}

	private Dictionary<string, TokenTreeNode> _forms;

	public string Token { get; private set; }

	public int Position { get; private set; }

	public int SegmentPositionInCompound { get; private set; }

	public int Length { get; private set; }

	public TokenTypes TokenType { get; private set; }

	public int SrcPos { get; private set; }

	public int SrcLen { get; private set; }

	public List<TokenTreeNode> Segments { get; private set; }

	public IEnumerable<TokenTreeNode> Forms
	{
		get
		{
			if (_forms != null)
			{
				return _forms.Values;
			}
			return null;
		}
	}

	public TokenTreeNode Clone()
	{
		TokenTreeNode tokenTreeNode = new TokenTreeNode(Token, Position, SegmentPositionInCompound, Length, SrcPos, SrcLen, TokenType);
		if (Segments != null)
		{
			tokenTreeNode.Segments = new List<TokenTreeNode>();
			foreach (TokenTreeNode segment in Segments)
			{
				TokenTreeNode item = segment.Clone();
				tokenTreeNode.Segments.Add(item);
			}
		}
		if (Forms != null)
		{
			tokenTreeNode._forms = new Dictionary<string, TokenTreeNode>();
			foreach (KeyValuePair<string, TokenTreeNode> form in _forms)
			{
				TokenTreeNode value = form.Value.Clone();
				tokenTreeNode._forms.Add(form.Key, value);
			}
		}
		return tokenTreeNode;
	}

	public TokenTreeNode(string token, int position, int segmentposition, int length, int srcPos, int srcLen, TokenTypes tokenType)
	{
		Token = token;
		Position = position;
		SegmentPositionInCompound = segmentposition;
		TokenType = tokenType;
		Segments = null;
		Length = length;
		SrcPos = srcPos;
		SrcLen = srcLen;
		_forms = null;
	}

	public TokenTreeNode AddSegment(string segment, int position, int segmentPositionInCompound, int srcPos, int srcLen)
	{
		if (Segments == null)
		{
			Segments = new List<TokenTreeNode>();
		}
		TokenTreeNode tokenTreeNode = new TokenTreeNode(segment, position, segmentPositionInCompound, 1, srcPos, srcLen, TokenTypes.Segment);
		Segments.Add(tokenTreeNode);
		Length = Segments.Count;
		return tokenTreeNode;
	}

	public TokenTreeNode AddForm(string form, bool fOriginalForm, int srcPos, int srcLen, TokenTypes tokenType)
	{
		if (form == Token)
		{
			return null;
		}
		if (_forms == null)
		{
			_forms = new Dictionary<string, TokenTreeNode>();
		}
		if (_forms.ContainsKey(form))
		{
			return null;
		}
		if (fOriginalForm)
		{
			string token = form;
			form = Token;
			Token = token;
		}
		TokenTreeNode tokenTreeNode = new TokenTreeNode(form, Position, SegmentPositionInCompound, Length, (srcPos == 0) ? SrcPos : srcPos, (srcLen == 0) ? SrcLen : srcLen, tokenType);
		_forms.Add(form, tokenTreeNode);
		return tokenTreeNode;
	}
}
