using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vmhMsvDe01.Data;
using vmhMsvDe01.Models;

namespace vmhMsvDe01.Controllers
{
    public class vmhComputerController : Controller
    {
        private readonly vmhDbContext _vmhContext;

        public vmhComputerController(vmhDbContext vmhContext)
        {
            _vmhContext = vmhContext;
        }

        // GET: vmhComputer/vmhIndex
        public async Task<IActionResult> vmhIndex()
        {
            var vmhList = await _vmhContext.vmhComputers.ToListAsync();
            return View(vmhList);
        }

        // GET: vmhComputer/vmhDetails/5
        public async Task<IActionResult> vmhDetails(int? id)
        {
            if (id == null) return NotFound();
            var vmhItem = await _vmhContext.vmhComputers.FindAsync(id);
            if (vmhItem == null) return NotFound();
            return View(vmhItem);
        }

        // GET: vmhComputer/vmhCreate
        public IActionResult vmhCreate()
        {
            return View();
        }

        // POST: vmhComputer/vmhCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> vmhCreate([Bind("vmhComId,vmhComName,vmhComPrice,vmhComImage,vmhComStatus")] vmhComputer vmhvmhComputer)
        {
            if (ModelState.IsValid)
            {
                _vmhContext.Add(vmhvmhComputer);
                await _vmhContext.SaveChangesAsync();
                return RedirectToAction(nameof(vmhIndex));
            }
            return View(vmhvmhComputer);
        }

        // GET: vmhComputer/vmhEdit/5
        public async Task<IActionResult> vmhEdit(int? id)
        {
            if (id == null) return NotFound();
            var vmhItem = await _vmhContext.vmhComputers.FindAsync(id);
            if (vmhItem == null) return NotFound();
            return View(vmhItem);
        }

        // POST: vmhComputer/vmhEdit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> vmhEdit(int id, [Bind("vmhComId,vmhComName,vmhComPrice,vmhComImage,vmhComStatus")] vmhComputer vmhvmhComputer)
        {
            if (id != vmhvmhComputer.vmhComId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _vmhContext.Update(vmhvmhComputer);
                    await _vmhContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!vmhComputerExists(vmhvmhComputer.vmhComId)) throw;
                }
                return RedirectToAction(nameof(vmhIndex));
            }
            return View(vmhvmhComputer);
        }

        // GET: vmhComputer/vmhDelete/5
        public async Task<IActionResult> vmhDelete(int? id)
        {
            if (id == null) return NotFound();
            var vmhItem = await _vmhContext.vmhComputers.FindAsync(id);
            if (vmhItem == null) return NotFound();
            return View(vmhItem);
        }

        // POST: vmhComputer/vmhDeleteConfirmed/5
        [HttpPost, ActionName("vmhDeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> vmhDeleteConfirmed(int id)
        {
            var vmhItem = await _vmhContext.vmhComputers.FindAsync(id);
            if (vmhItem != null)
            {
                _vmhContext.vmhComputers.Remove(vmhItem);
            }
            await _vmhContext.SaveChangesAsync();
            return RedirectToAction(nameof(vmhIndex));
        }

        private bool vmhComputerExists(int id)
        {
            return _vmhContext.vmhComputers.Any(e => e.vmhComId == id);
        }
    }
}
