using System.Linq;
using System.Runtime.CompilerServices;

namespace System.Web.Http;

[TypeForwardedFrom("System.Web.Http.OData, Version=5.1.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
public abstract class SingleResult
{
	public IQueryable Queryable { get; private set; }

	protected SingleResult(IQueryable queryable)
	{
		if (queryable == null)
		{
			throw Error.ArgumentNull("queryable");
		}
		Queryable = queryable;
	}

	public static SingleResult<T> Create<T>(IQueryable<T> queryable)
	{
		return new SingleResult<T>(queryable);
	}
}
[TypeForwardedFrom("System.Web.Http.OData, Version=5.1.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
public sealed class SingleResult<T> : SingleResult
{
	public new IQueryable<T> Queryable => base.Queryable as IQueryable<T>;

	public SingleResult(IQueryable<T> queryable)
		: base(queryable)
	{
	}
}
