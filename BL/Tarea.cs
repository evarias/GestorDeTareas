using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Tarea
    {
        public static ML.Result GetAll()
        {
                       ML.Result result = new ML.Result();
            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    var query = context.TareaGetAll().ToList();

                    if (query != null)
                    {
                        result.Objects = new List<object>();
                        foreach (var item in query)
                        {
                            ML.Tarea tarea = new ML.Tarea();
                            tarea.Prioridad = new ML.Prioridad();
                            tarea.Estado = new ML.Estado();

                            tarea.IdTarea = item.IdTarea;
                            tarea.Nombre = item.Nombre;
                            tarea.Descripcion = item.Descripcion;
                            tarea.Prioridad.IdPrioridad = Convert.ToInt32(item.IdPrioridad);
                            tarea.Prioridad.PrioridadDescripcion = item.PrioridadDescripcion;
                            tarea.Estado.IdEstado = Convert.ToInt32(item.IdEstado);
                            tarea.Estado.EstadoDescripcion = item.EstadoDescripcion;
                            tarea.FechaLimite = item.FechaLimite.ToString();
                            tarea.PorcentajeProgreso = Convert.ToInt32(item.PorcentajeProgreso);

                            result.Objects.Add(tarea);
                        }
                        result.Correct = true;

                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesagge = ex.Message;
            }
            return result;

        }

        public static ML.Result Add(ML.Tarea tarea)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    var query = context.TareaAdd(tarea.Nombre, tarea.Descripcion, tarea.Prioridad.IdPrioridad, tarea.Estado.IdEstado, Convert.ToDateTime(tarea.FechaLimite), tarea.PorcentajeProgreso);

                    if (query > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMesagge = "No se inserto la tarea";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMesagge = ex.Message;
               
            }

            return result;
        }

        public static ML.Result Delete(int IdTarea)
        {
           ML.Result result = new ML.Result();

            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    var query = (from tareaDB in context.Tareas
                                 where tareaDB.IdTarea == IdTarea
                                 select tareaDB).SingleOrDefault();

                    if (query != null)
                    {
                        context.Tareas.Remove(query);
                        int filasafectadas = context.SaveChanges();
                        if (filasafectadas > 0)
                        {
                            result.Correct = true;
                        }

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMesagge = "No se elimino la tarea";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesagge = ex.Message;
            }

            return result;
        }

        public static ML.Result GetById(int IdTarea) {
        
            ML.Result result = new ML.Result();
            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    var query = (from tareaDB in context.Tareas
                                 where tareaDB.IdTarea == IdTarea
                                 select tareaDB).SingleOrDefault();
                    
                    if (query != null)
                    {
                        ML.Tarea tarea = new ML.Tarea();
                        tarea.Prioridad = new ML.Prioridad();
                        tarea.Estado = new ML.Estado();

                        tarea.IdTarea = query.IdTarea;
                        tarea.Nombre = query.Nombre;
                        tarea.Descripcion = query.Descripcion;
                        tarea.Prioridad.IdPrioridad = Convert.ToInt32(query.IdPrioridad);
                        tarea.Prioridad.PrioridadDescripcion = query.Prioridad.Descripcion;
                        tarea.Estado.IdEstado = Convert.ToInt32(query.IdEstado);
                        tarea.Estado.EstadoDescripcion = query.Estado.Descripcion;
                        tarea.FechaLimite = query.FechaLimite.ToString("yyyy-MM-dd");
                        tarea.PorcentajeProgreso = Convert.ToInt32(query.PorcentajeProgreso);

                        result.Object = tarea;
                        result.Correct = true;

                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesagge = ex.Message;
            }
            return result;
        }

        public static ML.Result Update(ML.Tarea tarea)
        {
            ML.Result result = new ML.Result();
            try
            {
              
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    var query = (from tareaDB in context.Tareas
                                 where tareaDB.IdTarea == tarea.IdTarea
                                 select tareaDB).SingleOrDefault();
                   
                    if (query != null)
                    {
                        query.Nombre = tarea.Nombre;
                        query.Descripcion = tarea.Descripcion;
                        query.IdPrioridad = tarea.Prioridad.IdPrioridad;
                        query.IdEstado = tarea.Estado.IdEstado;
                        query.FechaLimite = Convert.ToDateTime(tarea.FechaLimite);
                        query.PorcentajeProgreso = tarea.PorcentajeProgreso;

                        int filasafectadas = context.SaveChanges();
                        if (filasafectadas > 0)
                        {
                            result.Correct = true;
                        }
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMesagge = "No se actualizo la tarea";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMesagge = ex.Message;
            }
            return result;
        }

        public static ML.Result GetAllSPVW(int IdPrioridad, int IdEstado)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.GestorDeTareasEntities context = new DL.GestorDeTareasEntities())
                {
                    
                    var query = context.TareaGetAllVIewSql(IdPrioridad, IdEstado);

                    if (query != null)
                    {
                        result.Objects = new List<object>();
                        foreach (var item in query)
                        {
                            ML.Tarea tarea = new ML.Tarea();
                            tarea.Prioridad = new ML.Prioridad();
                            tarea.Estado = new ML.Estado();

                            tarea.IdTarea = item.IdTarea;
                            tarea.Nombre = item.Nombre;
                            tarea.Descripcion = item.Descripcion;
                            tarea.Prioridad.IdPrioridad = Convert.ToInt32(item.IdPrioridad);
                            tarea.Prioridad.PrioridadDescripcion = item.PrioridadDescripcion;
                            tarea.Estado.IdEstado = Convert.ToInt32(item.IdEstado);
                            tarea.Estado.EstadoDescripcion = item.EstadoDescripcion;
                            tarea.FechaLimite = item.FechaLimite.ToString();
                            tarea.PorcentajeProgreso = Convert.ToInt32(item.PorcentajeProgreso);

                            result.Objects.Add(tarea);
                        }
                        result.Correct = true;

                    }
                }
            }
            catch (Exception ex) {
                result.Correct = false;
                result.ErrorMesagge = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
    }
}
