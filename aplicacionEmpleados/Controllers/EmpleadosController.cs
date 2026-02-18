using aplicacionEmpleados.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestSharp;
using Newtonsoft.Json;

namespace aplicacionEmpleados.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly EmpleadoContext _context;
        private const string url = "https://localhost:7237/api/Empleados/";

        public EmpleadosController(EmpleadoContext context)
        {
            _context = context;
        }

        // GET: Empleados
        public async Task<IActionResult> Index()
        {
            RestClient cliente = new RestClient();
            RestRequest peticion = new RestRequest(url, Method.Get);
            var res = await cliente.ExecuteGetAsync(peticion);

            List<Empleado> lista = (List<Empleado>)JsonConvert.DeserializeObject
            (res.Content,typeof(List<Empleado>));
            return View(lista);
            //return View(await _context.Empleados.ToListAsync());
        }

        // GET: Empleados/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var empleado = await _context.Empleados
            // .FirstOrDefaultAsync(m => m.id == id);
            /*if (empleado == null)
            {
                return NotFound();
            }*/
            RestClient cliente = new RestClient();
            RestRequest peticion = new RestRequest(url+id, Method.Get);
            var res = await cliente.ExecuteGetAsync(peticion);

            Empleado empleado  = (Empleado) JsonConvert.DeserializeObject
                (res.Content,typeof(Empleado));


            return View(empleado);
        }

        // GET: Empleados/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Empleados/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Nombre,Edad,NEmpleado,FechaIngreso,Honorarios")] Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                //_context.Add(empleado);
                //await _context.SaveChangesAsync();

                RestClient cliente = new RestClient();
                RestRequest peticion = new RestRequest(url,Method.Post);
                peticion.AddBody(empleado);
                var res = await cliente.ExecutePostAsync(peticion);

                return RedirectToAction(nameof(Index));
            }
            return View(empleado);
        }

        // GET: Empleados/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            RestClient cliente = new RestClient();
            RestRequest peticion = new RestRequest(url + id, Method.Get);

            var res = await cliente.ExecuteGetAsync(peticion);

            if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            Empleado empleado = (Empleado)JsonConvert.DeserializeObject(
                res.Content, typeof(Empleado));

            return View(empleado);
        }

        // POST: Empleados/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Empleados/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("id,Nombre,Edad,NEmpleado,FechaIngreso,Honorarios")] Empleado empleado)
        {
            if (id != empleado.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                RestClient cliente = new RestClient();
                RestRequest peticion = new RestRequest(url + id, Method.Put);

                peticion.AddBody(empleado);

                var res = await cliente.ExecuteAsync(peticion);

                if (res.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    return BadRequest();
                }
                else if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }

            return View(empleado);
        }

        // GET: Empleados/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var empleado = await _context.Empleados
            // .FirstOrDefaultAsync(m => m.id == id);

            RestClient cliente = new RestClient();
            RestRequest peticion = new RestRequest(url+id,Method.Get);

            var res =  await cliente.ExecuteGetAsync(peticion);

            Empleado empleado = (Empleado) JsonConvert.DeserializeObject(res.Content, typeof(Empleado));

            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        // POST: Empleados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            /*var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
            }

            await _context.SaveChangesAsync();*/


            RestClient cliente = new RestClient();
            RestRequest peticion = new RestRequest(url + id, Method.Delete);
            var res = await cliente.ExecuteDeleteAsync(peticion);

            if(res.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return BadRequest();
            }
            else if(res.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }else
            {
                return RedirectToAction(nameof(Index));
            }
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.id == id);
        }
    }
}
