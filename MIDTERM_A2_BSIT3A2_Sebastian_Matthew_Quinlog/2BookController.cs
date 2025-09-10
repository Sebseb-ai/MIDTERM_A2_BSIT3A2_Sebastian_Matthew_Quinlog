[HttpPost]
public async Task<IActionResult> Archive(int id)
{
    await _bookService.ArchiveBookAsync(id);
    return RedirectToAction("Index");
}

[HttpPost]
public async Task<IActionResult> Restore(int id)
{
    await _bookService.RestoreBookAsync(id);
    return RedirectToAction("Archive");
}

public async Task<IActionResult> Archive()
{
    var archivedBooks = await _bookService.GetArchivedBooksAsync();
    return View(archivedBooks);
}