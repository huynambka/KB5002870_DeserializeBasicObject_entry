using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSRule")]
public enum CssRuleType : ushort
{
	Unknown = 0,
	[DomName("STYLE_RULE")]
	Style = 1,
	[DomName("CHARSET_RULE")]
	Charset = 2,
	[DomName("IMPORT_RULE")]
	Import = 3,
	[DomName("MEDIA_RULE")]
	Media = 4,
	[DomName("FONT_FACE_RULE")]
	FontFace = 5,
	[DomName("PAGE_RULE")]
	Page = 6,
	[DomName("KEYFRAMES_RULE")]
	Keyframes = 7,
	[DomName("KEYFRAME_RULE")]
	Keyframe = 8,
	[DomName("NAMESPACE_RULE")]
	Namespace = 10,
	[DomName("COUNTER_STYLE_RULE")]
	CounterStyle = 11,
	[DomName("SUPPORTS_RULE")]
	Supports = 12,
	[DomName("DOCUMENT_RULE")]
	Document = 13,
	[DomName("FONT_FEATURE_VALUES_RULE")]
	FontFeatureValues = 14,
	[DomName("VIEWPORT_RULE")]
	Viewport = 15,
	[DomName("REGION_STYLE_RULE")]
	RegionStyle = 16
}
