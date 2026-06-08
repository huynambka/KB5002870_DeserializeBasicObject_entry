using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ShapeCore : VObjectCore
{
	private class RenderingEqualityComparerImpl : IEqualityComparer<ValueToken>
	{
		public bool Equals(ValueToken token1, ValueToken token2)
		{
			if (!(token1 is GenericValueNode genericValueNode))
			{
				return object.ReferenceEquals(token1, token2);
			}
			if (!(token2 is GenericValueNode genericValueNode2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(XFormProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(XFormProperty.Position);
			if (!XForm.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(QuickStyleProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(QuickStyleProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(ThemePropsProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(ThemePropsProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(LineFormatProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(LineFormatProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(FillFormatProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(FillFormatProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(GradientProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(GradientProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(EffectsProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(EffectsProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(BevelProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(BevelProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(Rotation3DProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(Rotation3DProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			return true;
		}

		public int GetHashCode(ValueToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			return token.GetHashCode();
		}
	}

	public new static readonly int MetaTypeId = MetaType.Register(typeof(ShapeCore), VObjectCore.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XFormProperty = MetaProperty.Register(VObjectCore.XFormProperty, MetaTypeId);

	public new static readonly MetaProperty LineFormatProperty = MetaProperty.Register(VObjectCore.LineFormatProperty, MetaTypeId);

	public new static readonly MetaProperty FillFormatProperty = MetaProperty.Register(VObjectCore.FillFormatProperty, MetaTypeId);

	public new static readonly MetaProperty XForm1DProperty = MetaProperty.Register(VObjectCore.XForm1DProperty, MetaTypeId);

	public new static readonly MetaProperty EventsProperty = MetaProperty.Register(VObjectCore.EventsProperty, MetaTypeId);

	public new static readonly MetaProperty LayerMembershipProperty = MetaProperty.Register(VObjectCore.LayerMembershipProperty, MetaTypeId);

	public new static readonly MetaProperty ForeignPropertiesProperty = MetaProperty.Register(VObjectCore.ForeignPropertiesProperty, MetaTypeId);

	public new static readonly MetaProperty TextBlockFormatProperty = MetaProperty.Register(VObjectCore.TextBlockFormatProperty, MetaTypeId);

	public new static readonly MetaProperty TextBlockXFormProperty = MetaProperty.Register(VObjectCore.TextBlockXFormProperty, MetaTypeId);

	public new static readonly MetaProperty AlignmentSettingsProperty = MetaProperty.Register(VObjectCore.AlignmentSettingsProperty, MetaTypeId);

	public new static readonly MetaProperty LockSettingsProperty = MetaProperty.Register(VObjectCore.LockSettingsProperty, MetaTypeId);

	public new static readonly MetaProperty HelpCopyrightProperty = MetaProperty.Register(VObjectCore.HelpCopyrightProperty, MetaTypeId);

	public new static readonly MetaProperty MiscelaneousProperty = MetaProperty.Register(VObjectCore.MiscelaneousProperty, MetaTypeId);

	public new static readonly MetaProperty ImagePropsProperty = MetaProperty.Register(VObjectCore.ImagePropsProperty, MetaTypeId);

	public new static readonly MetaProperty GroupPropsProperty = MetaProperty.Register(VObjectCore.GroupPropsProperty, MetaTypeId);

	public new static readonly MetaProperty ShapeLayoutProperty = MetaProperty.Register(VObjectCore.ShapeLayoutProperty, MetaTypeId);

	public new static readonly MetaProperty GradientProperty = MetaProperty.Register(VObjectCore.GradientProperty, MetaTypeId);

	public new static readonly MetaProperty QuickStyleProperty = MetaProperty.Register(VObjectCore.QuickStyleProperty, MetaTypeId);

	public new static readonly MetaProperty EffectsProperty = MetaProperty.Register(VObjectCore.EffectsProperty, MetaTypeId);

	public new static readonly MetaProperty BevelProperty = MetaProperty.Register(VObjectCore.BevelProperty, MetaTypeId);

	public new static readonly MetaProperty Rotation3DProperty = MetaProperty.Register(VObjectCore.Rotation3DProperty, MetaTypeId);

	public new static readonly MetaProperty ThemePropsProperty = MetaProperty.Register(VObjectCore.ThemePropsProperty, MetaTypeId);

	public new static readonly MetaProperty ReplacePropsProperty = MetaProperty.Register(VObjectCore.ReplacePropsProperty, MetaTypeId);

	internal static readonly IEqualityComparer<ValueToken> RenderingEqualityComparer = new RenderingEqualityComparerImpl();

	private ShapeCore(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ShapeCore(entry);
	}
}
