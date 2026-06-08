using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

internal sealed class CheckedBaseDocumentKey : IEquatable<CheckedBaseDocumentKey>
{
	public readonly string QuerySignature;

	private readonly string _userName;

	private readonly string _authData;

	private readonly int _hashCode;

	public CheckedBaseDocumentKey(string querySignature, BaseUser user)
	{
		QuerySignature = querySignature;
		_userName = user.UserString;
		_authData = user.ExtraAuthenticationData;
		string text = QuerySignature + _userName + _authData;
		_hashCode = text.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as CheckedBaseDocumentKey);
	}

	public bool Equals(CheckedBaseDocumentKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (QuerySignature != other.QuerySignature)
		{
			return false;
		}
		if (_userName != other._userName)
		{
			return false;
		}
		if (_authData != other._authData)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return _hashCode;
	}
}
