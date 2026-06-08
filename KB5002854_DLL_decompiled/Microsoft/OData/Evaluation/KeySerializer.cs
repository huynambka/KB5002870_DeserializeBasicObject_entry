using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.OData.Evaluation;

internal abstract class KeySerializer
{
	private sealed class DefaultKeySerializer : KeySerializer
	{
		internal override void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
		{
			AppendKeyWithParentheses(builder, keyProperties, getPropertyName, getPropertyValue);
		}
	}

	private sealed class SegmentKeySerializer : KeySerializer
	{
		internal SegmentKeySerializer()
		{
		}

		internal override void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
		{
			if (keyProperties.Count > 1)
			{
				AppendKeyWithParentheses(builder, keyProperties, getPropertyName, getPropertyValue);
			}
			else
			{
				AppendKeyWithSegments(builder, keyProperties, getPropertyValue);
			}
		}

		private static void AppendKeyWithSegments<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, object> getPropertyValue)
		{
			builder.Append('/');
			builder.Append(GetKeyValueAsString(getPropertyValue, keyProperties.Single(), LiteralFormatter.ForKeys(keysAsSegment: true)));
		}
	}

	private static readonly DefaultKeySerializer DefaultInstance = new DefaultKeySerializer();

	private static readonly SegmentKeySerializer SegmentInstance = new SegmentKeySerializer();

	internal static KeySerializer Create(bool enableKeyAsSegment)
	{
		if (enableKeyAsSegment)
		{
			return SegmentInstance;
		}
		return DefaultInstance;
	}

	internal abstract void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue);

	private static string GetKeyValueAsString<TProperty>(Func<TProperty, object> getPropertyValue, TProperty property, LiteralFormatter literalFormatter)
	{
		object value = getPropertyValue(property);
		return literalFormatter.Format(value);
	}

	private static void AppendKeyWithParentheses<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
	{
		LiteralFormatter literalFormatter = LiteralFormatter.ForKeys(keysAsSegment: false);
		builder.Append('(');
		bool flag = true;
		foreach (TProperty keyProperty in keyProperties)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				builder.Append(',');
			}
			if (keyProperties.Count != 1)
			{
				builder.Append(getPropertyName(keyProperty));
				builder.Append('=');
			}
			string keyValueAsString = GetKeyValueAsString(getPropertyValue, keyProperty, literalFormatter);
			builder.Append(keyValueAsString);
		}
		builder.Append(')');
	}
}
