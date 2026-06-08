using System;
using System.Collections.Generic;
using AngleSharp.Dom.Html;
using AngleSharp.Html;
using AngleSharp.Html.InputTypes;

namespace AngleSharp.Services.Default;

internal sealed class InputTypeFactory : IInputTypeFactory
{
	private delegate BaseInputType Creator(IHtmlInputElement input);

	private readonly Dictionary<string, Creator> creators = new Dictionary<string, Creator>(StringComparer.OrdinalIgnoreCase)
	{
		{
			InputTypeNames.Text,
			(IHtmlInputElement input) => new TextInputType(input, InputTypeNames.Text)
		},
		{
			InputTypeNames.Date,
			(IHtmlInputElement input) => new DateInputType(input, InputTypeNames.Date)
		},
		{
			InputTypeNames.Week,
			(IHtmlInputElement input) => new WeekInputType(input, InputTypeNames.Week)
		},
		{
			InputTypeNames.Datetime,
			(IHtmlInputElement input) => new DatetimeInputType(input, InputTypeNames.Datetime)
		},
		{
			InputTypeNames.DatetimeLocal,
			(IHtmlInputElement input) => new DatetimeLocalInputType(input, InputTypeNames.DatetimeLocal)
		},
		{
			InputTypeNames.Time,
			(IHtmlInputElement input) => new TimeInputType(input, InputTypeNames.Time)
		},
		{
			InputTypeNames.Month,
			(IHtmlInputElement input) => new MonthInputType(input, InputTypeNames.Month)
		},
		{
			InputTypeNames.Range,
			(IHtmlInputElement input) => new NumberInputType(input, InputTypeNames.Range)
		},
		{
			InputTypeNames.Number,
			(IHtmlInputElement input) => new NumberInputType(input, InputTypeNames.Number)
		},
		{
			InputTypeNames.Hidden,
			(IHtmlInputElement input) => new ButtonInputType(input, InputTypeNames.Hidden)
		},
		{
			InputTypeNames.Search,
			(IHtmlInputElement input) => new TextInputType(input, InputTypeNames.Search)
		},
		{
			InputTypeNames.Email,
			(IHtmlInputElement input) => new EmailInputType(input, InputTypeNames.Email)
		},
		{
			InputTypeNames.Tel,
			(IHtmlInputElement input) => new PatternInputType(input, InputTypeNames.Tel)
		},
		{
			InputTypeNames.Url,
			(IHtmlInputElement input) => new UrlInputType(input, InputTypeNames.Url)
		},
		{
			InputTypeNames.Password,
			(IHtmlInputElement input) => new PatternInputType(input, InputTypeNames.Password)
		},
		{
			InputTypeNames.Color,
			(IHtmlInputElement input) => new ColorInputType(input, InputTypeNames.Color)
		},
		{
			InputTypeNames.Checkbox,
			(IHtmlInputElement input) => new CheckedInputType(input, InputTypeNames.Checkbox)
		},
		{
			InputTypeNames.Radio,
			(IHtmlInputElement input) => new CheckedInputType(input, InputTypeNames.Radio)
		},
		{
			InputTypeNames.File,
			(IHtmlInputElement input) => new FileInputType(input, InputTypeNames.File)
		},
		{
			InputTypeNames.Submit,
			(IHtmlInputElement input) => new SubmitInputType(input, InputTypeNames.Submit)
		},
		{
			InputTypeNames.Reset,
			(IHtmlInputElement input) => new ButtonInputType(input, InputTypeNames.Reset)
		},
		{
			InputTypeNames.Image,
			(IHtmlInputElement input) => new ImageInputType(input, InputTypeNames.Image)
		},
		{
			InputTypeNames.Button,
			(IHtmlInputElement input) => new ButtonInputType(input, InputTypeNames.Button)
		}
	};

	public BaseInputType Create(IHtmlInputElement input, string type)
	{
		Creator value = null;
		if (string.IsNullOrEmpty(type))
		{
			type = InputTypeNames.Text;
		}
		if (!creators.TryGetValue(type, out value))
		{
			value = creators[InputTypeNames.Text];
		}
		return value(input);
	}
}
