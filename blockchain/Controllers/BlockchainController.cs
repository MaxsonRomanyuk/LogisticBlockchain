using blockchain.Data;
using blockchain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace blockchain.Controllers
{
    public class BlockchainController : Controller
    {
        private readonly BlockchainContext _context;
        public BlockchainController(BlockchainContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {

            var blocks = _context.Blocks
                .Include(b => b.Transaction) 
                .OrderBy(b => b.Id) 
                .ToList();

            return View(blocks);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Block block)
        {
            
                _context.Transactions.Add(block.Transaction);
                _context.SaveChanges();

                block.Timestamp = DateTime.UtcNow;

                var lastBlock = _context.Blocks.OrderByDescending(b => b.Id).FirstOrDefault();

                if (lastBlock != null)
                {
                    block.PreviousHash = lastBlock.Hash;
                }
                else
                {
                    block.PreviousHash = "000000";
                }

                block.TransactionId = block.Transaction.Id;

                block.Hash = block.CalculateHash();

                _context.Blocks.Add(block);
                _context.SaveChanges();

                return RedirectToAction("Index");
            
        }
    }
}
