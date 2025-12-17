using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace PL_MVC.Controllers
{
    public class TareaController : Controller
    {
        // GET: Tarea
        [HttpGet]
        public ActionResult GetAll()
        {
            ML.Result result = new ML.Result();
            ML.Tarea tarea = new ML.Tarea();
            tarea.Estado = new ML.Estado();
            tarea.Prioridad = new ML.Prioridad();
            int IdPrioridad = 0;
            int IdEstado = 0;
            result = BL.Tarea.GetAllSPVW(IdPrioridad, IdEstado);
            if (result.Correct)
            {
                tarea.Tareas = result.Objects;
            }

            result = BL.Estado.GetAll();
            if (result.Correct)
            {
                tarea.Estado.Estados = result.Objects;  
            }

            result = BL.Prioridad.GetAll();
            if (result.Correct)
            {
                tarea.Prioridad.Prioridades = result.Objects;
            }

            return View(tarea);
        }

        [HttpPost]
        public ActionResult GetAll(ML.Tarea tarea)
        {
            ML.Result result = new ML.Result();

            result = BL.Tarea.GetAllSPVW(tarea.Prioridad.IdPrioridad, tarea.Estado.IdEstado);
            if (result.Correct)
            {
                tarea.Tareas = result.Objects;
            }

            result = BL.Estado.GetAll();
            if (result.Correct)
            {
                tarea.Estado.Estados = result.Objects;
            }

            result = BL.Prioridad.GetAll();
            if (result.Correct)
            {
                tarea.Prioridad.Prioridades = result.Objects;
            }

            return View(tarea);
        }

        [HttpGet]
        public ActionResult Form(int? IdTarea)
        {
            ML.Tarea tarea = new ML.Tarea();
            ML.Result result = new ML.Result();
            tarea.Estado = new ML.Estado();
            tarea.Prioridad = new ML.Prioridad();

            if (IdTarea > 0)
            {

                result = BL.Tarea.GetById(IdTarea.Value);
                if (result.Correct)
                {
                    tarea = (ML.Tarea)result.Object;
                }

            }

            result = BL.Estado.GetAll();
            if (result.Correct)
            {
                tarea.Estado.Estados = result.Objects;
            }

            result = BL.Prioridad.GetAll();
            if (result.Correct)
            {
                tarea.Prioridad.Prioridades = result.Objects;
            }

            return View(tarea);

        }

        [HttpPost]
        public ActionResult Form(ML.Tarea tarea)
        {
            ML.Result result = new ML.Result();
            if (tarea.PorcentajeProgreso == 100)
            {
                tarea.Estado.IdEstado = 3;
            }

            if (tarea.IdTarea == 0)
            {
                result = BL.Tarea.Add(tarea);
                if (result.Correct)
                {
                    ViewBag.Message = "Tarea agregada correctamente";
                }

            }
            else
            {
                result = BL.Tarea.Update(tarea);

            }
            result = BL.Estado.GetAll();
            if (result.Correct)
            {
                tarea.Estado.Estados = result.Objects;
            }

            result = BL.Prioridad.GetAll();
            if (result.Correct)
            {
                tarea.Prioridad.Prioridades = result.Objects;
            }

            return RedirectToAction("GetAll");
        }
        public ActionResult Delete(int IdTarea)
        {
            ML.Result result = BL.Tarea.Delete(IdTarea);
            if (result.Correct)
            {
                ViewBag.Message = "Tarea eliminada correctamente";
            }

            return RedirectToAction("GetAll");
        }

    }
}