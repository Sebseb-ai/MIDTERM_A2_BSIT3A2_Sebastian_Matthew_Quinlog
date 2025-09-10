[HttpPost]
public async Task<IActionResult> PulloutCopy(int copyId, string reason)
{
    await _bookService.PulloutCopyAsync(copyId, reason);
    return RedirectToAction("Details", new { id = await GetBookIdFromCopyId(copyId) });
}

[HttpPost]
public async Task<IActionResult> RestoreCopy(int copyId)
{
    await _bookService.RestoreCopyAsync(copyId);
    return RedirectToAction("Details", new { id = await GetBookIdFromCopyId(copyId) });
}

private async Task<int> GetBookIdFromCopyId(int copyId)
{
    var copy = await _context.BookCopies.FindAsync(copyId);
    return copy?.BookId ?? 0;
}