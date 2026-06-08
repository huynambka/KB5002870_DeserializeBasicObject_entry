using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Performance;

public delegate Task<RetryableOperationResult<TInput, TOutput>> RetryableOperationCallback<TInput, TOutput>(IOperation parentOperation, TInput initialInput);
