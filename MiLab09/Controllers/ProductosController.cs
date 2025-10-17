using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MiLab09.Models;

namespace MiLab09.Controllers
{
    public class ProductosController : Controller
    {
        private List<Productos> ProductosEnSesion
        {
            get
            {
                if (Session["Productos"] == null)
                {
                    Session["Productos"] = new List<Productos>();
                    // Agregar algunos productos de ejemplo
                    var productos = new List<Productos>
                    {
                        new Productos { Id = 1, Nombre = "Laptop", Descripcion = "Laptop Gaming", Precio = 1500.99m, Stock = 10, FechaCreacion = DateTime.Now },
                        new Productos { Id = 2, Nombre = "Mouse", Descripcion = "Mouse Inalámbrico", Precio = 25.50m, Stock = 50, FechaCreacion = DateTime.Now }
                    };
                    Session["Productos"] = productos;
                }
                return (List<Productos>)Session["Productos"];
            }
            set
            {
                Session["Productos"] = value;
            }
        }

        // GET: Productos
        public ActionResult Index()
        {
            var productos = ProductosEnSesion;
            return View(productos);
        }

        // GET: Productos/Details/5
        public ActionResult Details(int id)
        {
            var producto = ProductosEnSesion.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Productos producto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var productos = ProductosEnSesion;
                    // Generar nuevo ID
                    producto.Id = productos.Count > 0 ? productos.Max(p => p.Id) + 1 : 1;
                    producto.FechaCreacion = DateTime.Now;

                    productos.Add(producto);
                    ProductosEnSesion = productos;

                    TempData["Mensaje"] = "Producto creado exitosamente";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el producto: " + ex.Message);
            }
            return View(producto);
        }

        // GET: Productos/Edit/5
        public ActionResult Edit(int id)
        {
            var producto = ProductosEnSesion.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Productos producto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var productos = ProductosEnSesion;
                    var productoExistente = productos.FirstOrDefault(p => p.Id == id);

                    if (productoExistente != null)
                    {
                        productoExistente.Nombre = producto.Nombre;
                        productoExistente.Descripcion = producto.Descripcion;
                        productoExistente.Precio = producto.Precio;
                        productoExistente.Stock = producto.Stock;

                        ProductosEnSesion = productos;

                        TempData["Mensaje"] = "Producto actualizado exitosamente";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        return HttpNotFound();
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el producto: " + ex.Message);
            }
            return View(producto);
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int id)
        {
            var producto = ProductosEnSesion.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                var productos = ProductosEnSesion;
                var producto = productos.FirstOrDefault(p => p.Id == id);

                if (producto != null)
                {
                    productos.Remove(producto);
                    ProductosEnSesion = productos;

                    TempData["Mensaje"] = "Producto eliminado exitosamente";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar el producto: " + ex.Message;
                return View();
            }
        }

        // Método adicional para limpiar sesión (opcional)
        public ActionResult LimpiarSesion()
        {
            Session.Remove("Productos");
            TempData["Mensaje"] = "Sesión de productos limpiada";
            return RedirectToAction("Index");
        }
    }
}