// 
// KardexController.cs
// 
// Author:
//   Eddy Zavaleta <eddy@mictlanix.com>
//   Eduardo Nieto <enieto@mictlanix.com>
// 
// Copyright (C) 2011-2016 Eddy Zavaleta, Mictlanix, and contributors.
// 
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Text;
using Castle.ActiveRecord;
using Mictlanix.BE.Model;
using Mictlanix.BE.Web.Helpers;
using Mictlanix.BE.Web.Models;
using Mictlanix.BE.Web.Mvc;
using NHibernate;


namespace Mictlanix.BE.Web.Controllers.Mvc {
	//FIXME: queries with discount column
	[Authorize]
	public class ReportsController : CustomController {
		#region Stock & Kardex

		public ViewResult WarehouseStockReport ()
		{

			return View ();
		}

		[HttpPost]
		public ActionResult WarehouseStockReport (int warehouse, string label, string brand, string productModel, bool showZeroInventory)
		{
			string sql = @"SELECT p.product_id id, p.brand Brand, p.model Model, p.code Code, p.name Name, SUM(quantity) Quantity
                            FROM lot_serial_tracking l 
                            INNER JOIN product p ON l.product = p.product_id
                            LEFT JOIN product_label pl ON pl.product = p.product_id
                            WHERE warehouse = :warehouse ";

			if (!string.IsNullOrEmpty (label)) {
				sql += "AND pl.label = :label ";
			}

			if (!string.IsNullOrWhiteSpace (brand)) {
				sql += "AND p.brand like :brand ";
			}

			if (!string.IsNullOrWhiteSpace (productModel)) {
				sql += "AND p.model like :productModel ";
			}

			sql += "GROUP BY l.product";

			if (!showZeroInventory) {
				sql += " HAVING SUM(quantity) <> 0 ";
			}

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Id", NHibernateUtil.Int32);
				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);

				if (!string.IsNullOrWhiteSpace (label)) {
					query.SetInt32 ("label", Int32.Parse (label));
				}

				if (!string.IsNullOrWhiteSpace (brand)) {
					query.SetString ("brand", brand);
				}

				if (!string.IsNullOrWhiteSpace (productModel)) {
					query.SetString ("productModel", productModel);
				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_WarehouseStockReport", items);
		}

		public ViewResult WarehouseStockByLotReport ()
		{

			return View ();
		}

		[HttpPost]
		public ActionResult WarehouseStockByLotReport (int warehouse, string brand)
		{

			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name, l.lot_number LotNumber, l.expiration_date ExpirationDate, SUM(quantity) Quantity
                            FROM lot_serial_tracking l INNER JOIN product p ON l.product = p.product_id
                            WHERE warehouse = :warehouse WHERE_BRAND
                            GROUP BY l.product, l.lot_number, l.expiration_date";

			if (string.IsNullOrWhiteSpace (brand)) {
				sql = sql.Replace ("WHERE_BRAND", string.Empty);
			} else {
				sql = sql.Replace ("WHERE_BRAND", "AND p.brand = :brand");
			}

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("LotNumber", NHibernateUtil.String);
				query.AddScalar ("ExpirationDate", NHibernateUtil.Date);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);

				if (!string.IsNullOrWhiteSpace (brand)) {
					query.SetString ("brand", brand);
				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_WarehouseStockByLotReport", items);
		}

		public ViewResult WarehouseStockBySerialNumberReport ()
		{

			return View ();
		}

		[HttpPost]
		public ActionResult WarehouseStockBySerialNumberReport (int warehouse)
		{

			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name, l.lot_number LotNumber, 
					l.expiration_date ExpirationDate, l.serial_number SerialNumber, SUM(quantity) Quantity
                            FROM lot_serial_tracking l INNER JOIN product p ON l.product = p.product_id
                            WHERE l.serial_number IS NOT NULL AND warehouse = :warehouse
                            GROUP BY l.product, l.lot_number, l.expiration_date, l.serial_number
							HAVING SUM(quantity) <> 0";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("SerialNumber", NHibernateUtil.String);
				query.AddScalar ("LotNumber", NHibernateUtil.String);
				query.AddScalar ("ExpirationDate", NHibernateUtil.Date);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);

				return query.DynamicList ();
			}, null);

			return PartialView ("_WarehouseStockBySerialNumberReport", items);
		}

		public ViewResult Kardex ()
		{

			ViewBag.Title = Resources.Kardex;
			return View (new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult Kardex (int warehouse, int product, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;


			//var balance2 = LotSerialTracking.Queryable.Where (x => x.Warehouse.Id == warehouse && x.Product.Id == product && x.Date.Date < start).Sum (y => (decimal?) y.Quantity) ?? 0.0m;


			string sql = @"SELECT DATE(l.date) Date, l.source Source, l.reference Reference, l.lot_number LotNumber,
						l.expiration_date ExpirationDate, SUM(quantity) Quantity
                            FROM lot_serial_tracking l
                            WHERE warehouse = :warehouse AND product = :product AND date >= :start AND date <= :end
                            GROUP BY DATE(l.date), l.source, l.reference, l.lot_number, l.expiration_date
                            ORDER BY l.date";

			string balance_query = @"SELECT IFNULL(SUM(quantity), 0) Quantity
                            FROM lot_serial_tracking l
                            WHERE warehouse = :warehouse AND product = :product AND date < :start";


			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Date", NHibernateUtil.Date);
				query.AddScalar ("Source", NHibernateUtil.Int32);
				query.AddScalar ("Reference", NHibernateUtil.Int32);
				query.AddScalar ("LotNumber", NHibernateUtil.String);
				query.AddScalar ("ExpirationDate", NHibernateUtil.Date);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);
				query.SetInt32 ("product", product);
				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);

				return query.DynamicList ();
			}, null);

			var balance = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (balance_query);

				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);
				query.SetInt32 ("product", product);
				query.SetDateTime ("start", start);

				return query.DynamicList ();
			}, null);

			ViewBag.OpeningBalance = (decimal) balance [0].Quantity;
			return PartialView ("_Kardex", items);
		}

		public ViewResult SerialNumberKardex ()
		{

			ViewBag.Title = Resources.SerialNumberKardex;
			return View ("Kardex", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult SerialNumberKardex (int warehouse, int product, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var balance = from x in LotSerialTracking.Queryable
						  where x.Warehouse.Id == warehouse && x.Product.Id == product && x.Date < start
						  select x.Quantity;

			ViewBag.OpeningBalance = balance.Count () > 0 ? balance.Sum () : 0m;

			string sql = @"SELECT l.date Date, l.source Source, l.reference Reference, l.lot_number LotNumber, l.expiration_date ExpirationDate, l.serial_number SerialNumber, quantity Quantity
                            FROM lot_serial_tracking l
                            WHERE warehouse = :warehouse AND product = :product AND date >= :start AND date <= :end
                            ORDER BY l.serial_number, l.date";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Date", NHibernateUtil.Date);
				query.AddScalar ("Source", NHibernateUtil.Int32);
				query.AddScalar ("Reference", NHibernateUtil.Int32);
				query.AddScalar ("LotNumber", NHibernateUtil.String);
				query.AddScalar ("ExpirationDate", NHibernateUtil.Date);
				query.AddScalar ("SerialNumber", NHibernateUtil.String);

				query.AddScalar ("Quantity", NHibernateUtil.Decimal);

				query.SetInt32 ("warehouse", warehouse);
				query.SetInt32 ("product", product);
				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);

				return query.DynamicList ();
			}, null);

			return PartialView ("_SerialNumberKardex", items);
		}

		#endregion

		#region Gross Profits

		public ViewResult GrossProfitsByCustomer ()
		{
			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.GrossProfitsByCustomer;
			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult GrossProfitsByCustomer (int store, DateRange dates)
		{
			var start = dates.StartDate.Date;
			var end = dates.EndDate.Date.AddDays (1).AddSeconds (-1);
			var qry = from x in SalesOrder.Queryable
					  from y in x.Details
					  where x.Store.Id == store &&
						  x.IsCompleted &&
						  x.IsPaid &&
						  !x.IsCancelled &&
						  x.Date >= start &&
						  x.Date <= end
					  select new {
						  Id = x.Customer.Id,
						  Name = x.Customer.Name,
						  Units = y.Quantity,
						  Total = y.Quantity * (y.Price - y.Cost),
						  Subtotal = y.Quantity * (y.Price - y.Cost) / (y.TaxRate + 1m)
					  };
			var qry2 = from x in qry.ToList ()
					   group x by new { x.Id, x.Name } into g
					   select new SummaryItem {
						   Id = g.Key.Id.ToString (),
						   Name = g.Key.Name,
						   Units = g.Sum (x => x.Units),
						   Total = g.Sum (x => x.Total),
						   Subtotal = g.Sum (x => x.Subtotal)
					   };
			var items = qry2.OrderByDescending (x => x.Total).ToList ();

			AnalyzeABC (items);

			return PartialView ("_SummaryReport", items);
		}

		public ViewResult GrossProfitsBySalesPerson ()
		{
			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.GrossProfitsBySalesPerson;
			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult GrossProfitsBySalesPerson (int store, DateRange dates)
		{
			var start = dates.StartDate.Date;
			var end = dates.EndDate.Date.AddDays (1).AddSeconds (-1);
			var qry = from x in SalesOrder.Queryable
					  from y in x.Details
					  where x.Store.Id == store &&
						  x.IsCompleted &&
						  x.IsPaid &&
						  !x.IsCancelled &&
						  x.Date >= start &&
						  x.Date <= end
					  select new {
						  Id = x.SalesPerson.Id,
						  Name = x.SalesPerson.FirstName + " " + x.SalesPerson.LastName,
						  Units = y.Quantity,
						  Total = y.Quantity * (y.Price - y.Cost),
						  Subtotal = y.Quantity * (y.Price - y.Cost) / (y.TaxRate + 1m)
					  };
			var qry2 = from x in qry.ToList ()
					   group x by new { x.Id, x.Name } into g
					   select new SummaryItem {
						   Id = g.Key.Id.ToString (),
						   Name = g.Key.Name,
						   Units = g.Sum (x => x.Units),
						   Total = g.Sum (x => x.Total),
						   Subtotal = g.Sum (x => x.Subtotal)
					   };
			var items = qry2.OrderByDescending (x => x.Total).ToList ();

			AnalyzeABC (items);

			return PartialView ("_SummaryReport", items);
		}

		public ViewResult GrossProfitsByProduct ()
		{
			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.GrossProfitsByProduct;
			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult GrossProfitsByProduct (int store, DateRange dates)
		{
			var start = dates.StartDate.Date;
			var end = dates.EndDate.Date.AddDays (1).AddSeconds (-1);
			var qry = from x in SalesOrder.Queryable
					  from y in x.Details
					  where x.Store.Id == store &&
					  x.IsCompleted &&
					  x.IsPaid &&
					  !x.IsCancelled &&
					  x.Date >= start &&
					  x.Date <= end
					  select new {
						  Id = y.ProductCode,
						  Name = y.ProductName,
						  Units = y.Quantity,
						  Total = y.Quantity * (y.Price - y.Cost),
						  Subtotal = y.Quantity * (y.Price - y.Cost) / (y.TaxRate + 1m)
					  };
			var qry2 = from x in qry.ToList ()
					   group x by new { x.Id, x.Name } into g
					   select new SummaryItem {
						   Id = g.Key.Id,
						   Name = g.Key.Name,
						   Units = g.Sum (x => x.Units),
						   Total = g.Sum (x => x.Total),
						   Subtotal = g.Sum (x => x.Subtotal),
					   };
			var items = qry2.OrderByDescending (x => x.Total).ToList ();

			AnalyzeABC (items);

			return PartialView ("_SummaryReport", items);
		}

		#endregion

		#region Best Selling Products

		public ViewResult BestSellingProductsByCustomer ()
		{
			ViewBag.EditorField = "customer";
			ViewBag.EditorTemplate = "CustomerSelector";
			ViewBag.Title = Resources.BestSellingProductsByCustomer;
			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult BestSellingProductsByCustomer (int customer, DateRange dates)
		{
			var start = dates.StartDate;
			var end = dates.EndDate;
			var qry = from x in SalesOrder.Queryable
					  from y in x.Details
					  where x.Customer.Id == customer &&
						  x.IsCompleted &&
						  x.IsPaid &&
						  !x.IsCancelled &&
						  x.Date >= start &&
						  x.Date <= end
					  select new {
						  Id = y.ProductCode,
						  Name = y.ProductName,
						  Units = y.Quantity,
						  Total = y.Quantity * y.Price,
						  Subtotal = y.Quantity * y.Price / (y.TaxRate + 1m)
					  };
			var qry2 = from x in qry.ToList ()
					   group x by new { x.Id, x.Name } into g
					   select new SummaryItem {
						   Id = g.Key.Id,
						   Name = g.Key.Name,
						   Units = g.Sum (x => x.Units),
						   Total = g.Sum (x => x.Total),
						   Subtotal = g.Sum (x => x.Subtotal),
					   };
			var items = qry2.OrderByDescending (x => x.Total).ToList ();

			AnalyzeABC (items);

			return PartialView ("_SummaryReport", items);
		}

		public ViewResult BestSellingProductsBySalesPerson ()
		{
			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.BestSellingProductsBySalesPerson;
			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult BestSellingProductsBySalesPerson (int employee, DateRange dates)
		{
			var start = dates.StartDate;
			var end = dates.EndDate;
			var qry = from x in SalesOrder.Queryable
					  from y in x.Details
					  where x.SalesPerson.Id == employee &&
						  x.IsCompleted &&
						  x.IsPaid &&
						  !x.IsCancelled &&
						  x.Date >= start &&
						  x.Date <= end
					  select new {
						  Id = y.ProductCode,
						  Name = y.ProductName,
						  Units = y.Quantity,
						  Total = y.Quantity * y.Price,
						  Subtotal = y.Quantity * y.Price / (y.TaxRate + 1m)
					  };
			var qry2 = from x in qry.ToList ()
					   group x by new { x.Id, x.Name } into g
					   select new SummaryItem {
						   Id = g.Key.Id,
						   Name = g.Key.Name,
						   Units = g.Sum (x => x.Units),
						   Total = g.Sum (x => x.Total),
						   Subtotal = g.Sum (x => x.Subtotal)
					   };
			var items = qry2.OrderByDescending (x => x.Total).ToList ();

			AnalyzeABC (items);

			return PartialView ("_SummaryReport", items);
		}

		#endregion

		//public ViewResult CustomerDebt ()
		//{

		//	ViewBag.EditorField = "customer";
		//	ViewBag.EditorTemplate = "CustomerSelector";
		//	ViewBag.Title = Resources.CustomerDebt;
		//	return View ("SummaryReport", new DateRange (DateTime.Now.AddDays (1 - DateTime.Now.Day), DateTime.Now));
		//}

		//[HttpPost]
		public ViewResult CustomersDebtSummary ()
		{
			var dt = DateTime.Now;

			var filter = new CustomersStatusFilter {
				DateRange = new DateRange {
					StartDate = dt.AddDays (-60),
					EndDate = dt
				},
				OnlyCredits = false,
				OnlyDebtors = true
			};
			return View ("CustomersDebtSummary", filter);

		}

		private string GetSalesOrdersDetailsSQLQuery ()
		{
			return @"
				SELECT 	so.sales_order_id 'sales_order_id', 
							so.payment_terms 'terms' ,
							IF(so.payment_terms = 0, 'contado', 'crédito') 'terms_name',
							c.credit_limit, 
							c.credit_days, 
							so.due_date AS 'due_date', 
							crtr.employee_id 'creator_id',
							crtr.nickname 'creator_nickname', 
							sp.employee_id 'salesperson_id' ,
							sp.nickname 'salesperson_nickname', 
							c.customer_id 'customer_id',
							c.name 'customer_name',
							c.code 'customer_code' ,
							c.disabled 'customer_disabled',
							so.date 'sales_order_date', 
							t1.total 'sales_order_total',
							t1.ordered_quantity 'ordered_quantity',
							t2.refund 'sales_order_refund',
							t2.refund_ids 'sales_order_refund_ids',
							t3.paid, -(t1.total - IFNULL(t2.refund, 0) - IFNULL(t3.paid, 0)) AS 'sales_order_balance',
							t3.payments 'sales_order_payments', 
							t3.last_payment 'sales_order_last_payment', 
							t4.on_delivery 'sales_order_payments_on_delivery_unregistered',
							t5.delivered_quantity 'delivered_quantity',
							t5.delivery_order_ids 'delivery_order_ids',
							t6.fiscal_ids 'fiscal_ids',
							so.paid 'sales_order_paid_status', 
							if( NOW() > so.due_date AND so.paid = 0 AND (-(t1.total - IFNULL(t2.refund, 0) - IFNULL(t3.paid, 0)) < 0), 1, 0 ) AS 'sales_order_due_status'
				FROM sales_order so 
				JOIN employee sp ON so.salesperson = sp.employee_id
				JOIN employee crtr ON so.creator = crtr.employee_id
				JOIN customer c ON so.customer = c.customer_id
				JOIN (SELECT sod.sales_order, SUM(sod.quantity) ordered_quantity,
								ROUND(SUM(sod.quantity * sod.price * (1-sod.discount_rate)) * (IF(sod.tax_included = 1, 1, 1 + sod.tax_rate)),2) AS total 
								FROM sales_order_detail sod 
								GROUP BY sod.sales_order) AS t1 ON t1.sales_order = so.sales_order_id
				LEFT JOIN (SELECT cr.sales_order, ROUND(SUM(crd.quantity * crd.price * (1-crd.discount)),2) AS refund,
									GROUP_CONCAT(DISTINCT cr.customer_refund_id ORDER BY cr.customer_refund_id SEPARATOR '|') refund_ids
								FROM customer_refund cr
								JOIN customer_refund_detail crd ON crd.customer_refund = cr.customer_refund_id
								WHERE cr.completed = 1 AND cr.cancelled = 0
								GROUP BY cr.sales_order) AS t2 ON t2.sales_order = so.sales_order_id
				LEFT JOIN (SELECT sop.sales_order, sop.customer_payment, MAX(cp.date) last_payment, 
									GROUP_CONCAT( 
									CASE 
										WHEN cp.method = 1  THEN CONCAT('Efectivo: $', FORMAT(sop.amount, 2))
										WHEN cp.method = 3  THEN CONCAT('Transferencia: $', FORMAT(sop.amount, 2))
										WHEN cp.method = 4  THEN CONCAT('T. Crédito: $', FORMAT(sop.amount, 2))
										WHEN cp.method = 12 THEN CONCAT('Dación: $', FORMAT(sop.amount, 2))	
										WHEN cp.method = 28 THEN CONCAT('T. Débito: $', FORMAT(sop.amount, 2))						
										ELSE CONCAT('*Nuevo*: ', cp.customer_payment_id, ' $', FORMAT(sop.amount, 2))
										END
									 SEPARATOR '|') payments, SUM(sop.amount) paid
								FROM sales_order_payment sop 
								JOIN customer_payment cp ON sop.customer_payment = cp.customer_payment_id
								GROUP BY sop.sales_order) AS t3 ON t3.sales_order = so.sales_order_id
				LEFT JOIN (SELECT sop.sales_order, SUM(sop.amount) on_delivery
								FROM sales_order_payment sop 
								JOIN customer_payment cp ON sop.customer_payment = cp.customer_payment_id
								WHERE cp.cash_session IS null
								GROUP BY sop.sales_order) AS t4 ON t4.sales_order = so.sales_order_id
				LEFT JOIN (SELECT s.sales_order_id, SUM(dod.quantity) delivered_quantity, 
								GROUP_CONCAT(DISTINCT delo.delivery_order_id SEPARATOR '|') delivery_order_ids 
								FROM delivery_order_detail dod 
								LEFT JOIN delivery_order delo ON dod.delivery_order = delo.delivery_order_id
								LEFT JOIN sales_order_detail sd ON dod.sales_order_detail = sd.sales_order_detail_id
								LEFT JOIN sales_order s ON sd.sales_order = s.sales_order_id
								WHERE delo.cancelled = 0 AND delo.completed = 1
								GROUP BY s.sales_order_id) AS t5 ON so.sales_order_id = t5.sales_order_id
				LEFT JOIN (SELECT sod.sales_order, GROUP_CONCAT(DISTINCT CONCAT(fd.fiscal_document_id,'-',fd.batch, fd.serial) SEPARATOR '|') fiscal_ids 
								FROM fiscal_document_detail fdd 
								JOIN fiscal_document fd ON fd.fiscal_document_id = fdd.document
								JOIN sales_order_detail sod ON fdd.order_detail = sod.sales_order_detail_id
								JOIN sales_order so ON sod.sales_order = so.sales_order_id
								WHERE fd.completed = 1 AND fd.cancelled = 0
								GROUP BY sod.sales_order) as t6 on so.sales_order_id = t6.sales_order
				WHERE so.completed = 1 AND so.cancelled = 0 AND date(so.creation_time) > '2024-01-01'
			";
		}

		private string GetCustomerCreditsSQLQuery ()
		{
			return @"
				SELECT 	cp.customer 'customer_id',
							cp.customer_payment_id 'payment_id',
							cp.date 'date',
							cp.payment_type 'payment_type',
							cp.method 'method',
							cp.reference 'reference',
							cp.amount 'amount',
							IFNULL(t1.allocated, 0) 'allocated',
							cp.amount - IFNULL(t1.allocated, 0) 'available'
				FROM customer_payment cp
				LEFT JOIN credit_note cn ON cn.customer_payment = cp.customer_payment_id
				LEFT JOIN (SELECT sop.customer_payment, SUM(sop.amount + sop.amount_change) allocated
								FROM sales_order_payment sop
								GROUP BY sop.customer_payment) AS t1 ON t1.customer_payment = cp.customer_payment_id
				WHERE (cp.payment_type IN (2, 3)
						OR (cp.payment_type = 4 AND cn.credit_note_id IS NOT NULL AND cn.cash_session IS NULL))
					AND cp.amount - IFNULL(t1.allocated, 0) > 0.01
			";
		}

		private string GetCommissionDetailsSQLQuery ()
		{
			string query = @"WITH details_orders AS (
				SELECT so.sales_order_id sales_order, sod.sales_order_detail_id sales_order_detail, sod.quantity, 
				ROUND((sod.price * (1-sod.discount_rate)* (1 + IF(sod.tax_included = 1, 0, sod.tax_rate))),2) price,
				sod.product, sod.product_name, so.salesperson osp, c.salesperson csp,
				so.paid, c.name customer, so.date, so.modification_time, 'sales' movement,
				IF(so.paid = 1 AND so.modification_time BETWEEN :start AND :end, 1, 0 ) payable
				FROM sales_order so
				JOIN sales_order_detail sod ON so.sales_order_id = sod.sales_order
				JOIN customer c ON c.customer_id = so.customer
				WHERE (
					so.modification_time BETWEEN :start AND :end AND so.paid = 1
				) AND so.completed = 1 AND so.cancelled = 0
				AND (so.salesperson WHERE_SALESPERSON 
					OR c.salesperson WHERE_SALESPERSON)
			),
			details_refunds AS(
				SELECT  deto.sales_order, crd.sales_order_detail, crd.quantity,
				ROUND((-1)*(crd.price * (1-crd.discount)* (1 + IF(crd.tax_included = 1, 0, crd.tax_rate))),2) price,
				crd.product, crd.product_name, deto.osp, deto.csp, deto.paid, deto.customer, cr.date,
				cr.modification_time, 'refund' movement,
				IF(deto.paid = 1 AND deto.modification_time BETWEEN :start AND :end, 1, 0 ) payable
				FROM customer_refund_detail crd
				JOIN customer_refund cr ON crd.customer_refund = cr.customer_refund_id
				JOIN details_orders deto ON deto.sales_order_detail = crd.sales_order_detail
				WHERE cr.modification_time <= :end
				AND cr.completed = 1 AND cr.cancelled = 0
				UNION
				SELECT sod.sales_order ,crd.sales_order_detail, crd.quantity,
				ROUND((-1)*(crd.price * (1-crd.discount)* (1 + IF(crd.tax_included = 1, 0, crd.tax_rate))),2) price,
				crd.product, crd.product_name, so.salesperson, c.salesperson, so.paid, c.name customer, cr.date,
				cr.modification_time,  'refund' movement,
				IF(so.paid = 1 AND cr.modification_time BETWEEN :start AND :end, 1, 0 ) payable
				FROM customer_refund_detail crd
				JOIN customer_refund cr ON crd.customer_refund = cr.customer_refund_id
				JOIN sales_order_detail sod ON crd.sales_order_detail = sod.sales_order_detail_id
				JOIN sales_order so ON sod.sales_order = so.sales_order_id
				JOIN customer c ON so.customer = c.customer_id
				WHERE cr.modification_time BETWEEN :start AND :end AND so.paid = 1
				AND so.modification_time < :start
				AND cr.completed = 1 AND cr.cancelled = 0 AND 
				(so.salesperson WHERE_SALESPERSON
					OR c.salesperson WHERE_SALESPERSON)
			),
			details AS (
			SELECT * FROM details_refunds cr
			UNION 
			SELECT * FROM details_orders deto
			),
			commission_detail_lifetime_customer AS(
				SELECT d.sales_order, d.sales_order_detail, d.csp salesperson, d.osp, d.customer, d.paid, d.date, d.modification_time,
					d.product, d.product_name,	d.price, d.quantity, ROUND((d.price * d.quantity) , 2) total_detail ,
					(IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) commission_rate, 
					ROUND((d.price * d.quantity * IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) , 2) commission,
					cm.name label, (SELECT name FROM commission_participation WHERE commission_participation_id = 1) participation, ifnull(cs.participation_rate,0) participation_rate,
					d.payable
				FROM details d
				LEFT JOIN commission_product cp ON cp.product = d.product
				LEFT JOIN commission cm ON cm.commission_id = cp.commission
				LEFT JOIN commission_salesperson cs ON cs.salesperson = d.csp AND cs.commission_participation = 1 
				AND cs.commission = cp.commission
				WHERE d.csp = d.osp AND d.csp WHERE_SALESPERSON
			),
			commission_detail_customer_service AS(
				SELECT d.sales_order, d.sales_order_detail, d.osp salesperson, d.csp, d.customer, d.paid, d.date, d.modification_time,
					d.product, d.product_name,	d.price, d.quantity, ROUND((d.price * d.quantity) , 2) total_detail,
										(IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) commission_rate,
					ROUND((d.price * d.quantity * IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) , 2) commission,
					cm.name label, (SELECT name FROM commission_participation WHERE commission_participation_id = 2) participation, cs.participation_rate,
					d.payable
				FROM details d
				LEFT JOIN commission_product cp ON cp.product = d.product
				LEFT JOIN commission cm ON cm.commission_id = cp.commission
				LEFT JOIN commission_salesperson cs ON cs.salesperson = d.osp AND cs.commission_participation = 2
				AND cs.commission = cp.commission
				WHERE d.csp != d.osp AND d.osp WHERE_SALESPERSON
			),
			commission_detail_on_field AS(
				SELECT d.sales_order, d.sales_order_detail, d.csp salesperson, d.osp ,d.customer, d.paid, d.date, d.modification_time,
					d.product, d.product_name,	d.price, d.quantity, ROUND((d.price * d.quantity) , 2) total_detail,
										(IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) commission_rate, 
					ROUND((d.price * d.quantity * IFNULL(cm.commission_rate,0) * IFNULL(cs.participation_rate,0)) , 2) commission,
					cm.name label, (SELECT name FROM commission_participation WHERE commission_participation_id = 3) participation, cs.participation_rate,
					d.payable
				FROM details d
				LEFT JOIN commission_product cp ON cp.product = d.product
				LEFT JOIN commission cm ON cm.commission_id = cp.commission
				LEFT JOIN commission_salesperson cs ON cs.salesperson = d.csp AND cs.commission_participation = 3 
				AND cs.commission = cp.commission
				WHERE d.csp != d.osp and d.csp WHERE_SALESPERSON
			),
 			detailed AS(
			SELECT * FROM commission_detail_on_field
			UNION
			SELECT * FROM commission_detail_customer_service
			UNION
			SELECT * FROM commission_detail_lifetime_customer)
			SELECT sales_order SalesOrder,
				sales_order_detail SalesOrderDetail,
				salesperson SalesPerson,
				customer Customer,
				date OrderDate,
				modification_time PaymentDate,
				label Label,
				product_name ProductName,
				product ProductId,
				total_detail TotalDetail,
				concat(round(IFNULL(commission_rate,0) * 100, 2), '%') CommissionRate,
				commission Commission,
				price Price,
				quantity Quantity,
				participation Participation,
				paid PaidStatus,
				IF(price < 0, 'DEVOLUCIÓN', 'PEDIDO') Movement,
				if(paid = 0, 'A SALDAR', 'PAGADO') Paid,
				payable Payable
				FROM detailed
				ORDER BY paid DESC";

			return query;
		}

		[HttpPost]
		public ActionResult CustomersDebtSummary (CustomersStatusFilter filter)
		{

			string ONLY_CREDITS_FILTER = filter.OnlyCredits ? " AND op.terms = 1" : string.Empty;
			string ONLY_DEBTORS_FILTER = filter.OnlyDebtors ? " HAVING (Balance < 0 OR PendingAtCashier < 0 OR OnDelivery > 0.01)" : string.Empty;
			//string CUSTOMER_ID_FILTER = filter.CustomerId.HasValue? " AND op.customer_id = " + filter.CustomerId.Value : string.Empty;
			string CUSTOMER_ID_FILTER = !string.IsNullOrEmpty (filter.CustomerName) ? " AND op.customer_name like '%" + filter.CustomerName + "%'" : string.Empty;

			string REPORT = GetSalesOrdersDetailsSQLQuery ();
			string CREDITS = GetCustomerCreditsSQLQuery ();

			string sql = @"	SELECT dbt.*,
					IFNULL(crd.prepayments, 0) AS Prepayments,
					IFNULL(crd.credit_notes, 0) AS CreditNotes,
					dbt.Balance + IFNULL(crd.prepayments, 0) + IFNULL(crd.credit_notes, 0) AS NetBalance
					FROM (SELECT op.customer_id AS CustomerId, op.customer_name AS CustomerName,
						op.customer_code AS CustomerCode, op.credit_limit CreditLimit,
						op.credit_days CreditDays, MAX(op.customer_disabled) CustomerDeleted,
						SUM(op.sales_order_total) Total,
						SUM(op.sales_order_due_status) NumberOfOverdueOrders,
						COUNT(*) NumberOfOrders,
						SUM(op.sales_order_refund) Refunds, SUM(op.paid) Payment,
						SUM(IF(op.terms = 1 AND op.sales_order_paid_status = 0, op.sales_order_balance, 0)) AS Balance,
						SUM(IF(op.terms = 0 AND op.sales_order_paid_status = 0 AND op.sales_order_balance < 0, op.sales_order_balance, 0)) AS PendingAtCashier,
						SUM(op.sales_order_payments_on_delivery_unregistered) AS OnDelivery, 
						MIN(op.due_date) AS OldestOverdueDate 
						FROM (REPORT) AS op
						WHERE op.sales_order_date BETWEEN :start AND :end
						CUSTOMER_ID_FILTER
						GROUP BY op.customer_id
						ONLY_DEBTORS_FILTER) AS dbt
					LEFT JOIN (SELECT crd.customer_id,
							SUM(IF(crd.payment_type = 4, crd.available, 0)) credit_notes,
							SUM(IF(crd.payment_type <> 4, crd.available, 0)) prepayments
							FROM (CREDITS) AS crd
							GROUP BY crd.customer_id) AS crd ON crd.customer_id = dbt.CustomerId
					ORDER BY dbt.OldestOverdueDate";

			sql = sql.Replace ("ONLY_CREDITS_FILTER", ONLY_CREDITS_FILTER);
			sql = sql.Replace ("ONLY_DEBTORS_FILTER", ONLY_DEBTORS_FILTER);
			sql = sql.Replace ("CUSTOMER_ID_FILTER", CUSTOMER_ID_FILTER);
			sql = sql.Replace ("CREDITS", CREDITS);
			sql = sql.Replace ("REPORT", REPORT);

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("CustomerId", NHibernateUtil.Int32);
				query.AddScalar ("CustomerName", NHibernateUtil.String);
				query.AddScalar ("CustomerCode", NHibernateUtil.String);
				query.AddScalar ("CreditLimit", NHibernateUtil.Decimal);
				query.AddScalar ("CreditDays", NHibernateUtil.Int32);
				query.AddScalar ("CustomerDeleted", NHibernateUtil.Boolean);
				query.AddScalar ("Total", NHibernateUtil.Decimal);
				query.AddScalar ("NumberOfOrders", NHibernateUtil.Int32);
				query.AddScalar ("NumberOfOverdueOrders", NHibernateUtil.Int32);
				query.AddScalar ("Refunds", NHibernateUtil.Decimal);
				query.AddScalar ("Payment", NHibernateUtil.Decimal);
				query.AddScalar ("Balance", NHibernateUtil.Decimal);
				query.AddScalar ("PendingAtCashier", NHibernateUtil.Decimal);
				query.AddScalar ("Prepayments", NHibernateUtil.Decimal);
				query.AddScalar ("CreditNotes", NHibernateUtil.Decimal);
				query.AddScalar ("NetBalance", NHibernateUtil.Decimal);
				query.AddScalar ("OnDelivery", NHibernateUtil.Decimal);
				query.AddScalar ("OldestOverdueDate", NHibernateUtil.Date);

				//query.SetParameter ("start", filter.DateRange.StartDate);
				//query.SetParameter ("end", filter.DateRange.EndDate);
				query.SetParameter ("start", new DateTime (2024, 01, 01));
				query.SetParameter ("end", DateTime.Now);

				return query.DynamicList ();
			}, null);


			return PartialView ("_CustomersDebtSummary", items.ToList ());
		}

		public ActionResult PrintCustomerDebtReport (int id)
		{
			// A soft-deleted customer may still owe money, so don't filter out deleted ones
			var customer = Customer.TryFind (id);

			if (customer == null)
				return HttpNotFound ();

			var item = new CustomerDebtViewModel {
				Customer = customer,
				OnlyDebts = false,
				OnlyCredits = false,
				DateRange = new DateRange { StartDate = new DateTime (2024, 01, 01), EndDate = DateTime.Now }
			};

			item = GetCustomerDebtInfo (item);

			return View (item);

		}

		public ActionResult CustomerDebtReport (int id)
		{
			// A soft-deleted customer may still owe money, so don't filter out deleted ones
			var customer = Customer.TryFind (id);

			if (customer == null)
				return HttpNotFound ();

			var viewModel = new CustomerDebtViewModel {
				Customer = customer,
				DateRange = new DateRange { StartDate = new DateTime (2024, 01, 01), EndDate = DateTime.Now },
				OnlyCredits = false,
				OnlyDebts = false,
			};

			var items = GetCustomerDebtInfo (viewModel);

			return View ("CustomerDebtReport", items);
		}

		private CustomerDebtViewModel GetCustomerDebtInfo (CustomerDebtViewModel model)
		{

			var ONLY_CREDITS = model.OnlyCredits ? " AND rpt.terms = 1 " : string.Empty;
			var ONLY_DEBTS = model.OnlyDebts ? " HAVING Balance < 0 " : string.Empty;
			var REPORT = GetSalesOrdersDetailsSQLQuery ();
			var start = model.DateRange.StartDate.Date;
			var end = model.DateRange.EndDate.AddDays (1).Date;

			string sql = @"	SELECT
						sales_order_id SalesOrderId,
						sales_order_date Date,
						customer_name CustomerName,
						terms_name Terms,
						terms TermsId,
						fiscal_ids FiscalDocumentIds,
						due_date DueDate,
						creator_nickname User,
						salesperson_nickname SalesPerson,
						ordered_quantity OrderedQuantity,
						delivered_quantity DeliveredQuantity,
						delivery_order_ids DeliveryOrderIds, 
						sales_order_total Total,
						sales_order_refund Refund,
						sales_order_refund_ids RefundsInfo,
						paid Paid,
						sales_order_balance AS Balance,
						sales_order_payments PaymentsInfo,
						sales_order_payments_on_delivery_unregistered OnDelivery,
						sales_order_paid_status OrderPaidStatus,
						sales_order_due_status Overdue
					FROM (REPORT) AS rpt
					WHERE rpt.customer_id = :customer_id
					AND rpt.sales_order_date BETWEEN :start AND :end
					ONLY_CREDITS
					ONLY_DEBTS
					ORDER BY sales_order_id DESC;";

			sql = sql.Replace ("ONLY_CREDITS", ONLY_CREDITS);
			sql = sql.Replace ("ONLY_DEBTS", ONLY_DEBTS);
			sql = sql.Replace ("REPORT", REPORT);

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrderId", NHibernateUtil.Int32);
				query.AddScalar ("Date", NHibernateUtil.Date);
				query.AddScalar ("CustomerName", NHibernateUtil.String);
				query.AddScalar ("Terms", NHibernateUtil.String);
				query.AddScalar ("TermsId", NHibernateUtil.Int32);
				query.AddScalar ("FiscalDocumentIds", NHibernateUtil.String);
				query.AddScalar ("DueDate", NHibernateUtil.Date);
				query.AddScalar ("SalesPerson", NHibernateUtil.String);
				query.AddScalar ("User", NHibernateUtil.String);
				query.AddScalar ("Total", NHibernateUtil.Decimal);
				query.AddScalar ("Refund", NHibernateUtil.Decimal);
				query.AddScalar ("RefundsInfo", NHibernateUtil.String);
				query.AddScalar ("Paid", NHibernateUtil.Decimal);
				query.AddScalar ("Balance", NHibernateUtil.Decimal);
				query.AddScalar ("OrderedQuantity", NHibernateUtil.Decimal);
				query.AddScalar ("DeliveredQuantity", NHibernateUtil.Decimal);
				query.AddScalar ("PaymentsInfo", NHibernateUtil.String);
				query.AddScalar ("DeliveryOrderIds", NHibernateUtil.String);
				query.AddScalar ("OnDelivery", NHibernateUtil.Decimal);
				query.AddScalar ("OrderPaidStatus", NHibernateUtil.Boolean);
				query.AddScalar ("Overdue", NHibernateUtil.Int32);

				query.SetParameter ("customer_id", model.Customer.Id);
				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				return query.DynamicList ();
			}, null);

			model.SalesOrders = items;
			model.AvailableCredits = GetCustomerCredits (model.Customer.Id);

			return model;
		}

		private IList<dynamic> GetCustomerCredits (int customer)
		{
			string sql = @"	SELECT
						payment_id PaymentId,
						date Date,
						payment_type PaymentType,
						method Method,
						reference Reference,
						amount Amount,
						allocated Allocated,
						available Available
					FROM (CREDITS) AS crd
					WHERE crd.customer_id = :customer_id
					ORDER BY date;";

			sql = sql.Replace ("CREDITS", GetCustomerCreditsSQLQuery ());

			return (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("PaymentId", NHibernateUtil.Int32);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("PaymentType", NHibernateUtil.Int32);
				query.AddScalar ("Method", NHibernateUtil.Int32);
				query.AddScalar ("Reference", NHibernateUtil.String);
				query.AddScalar ("Amount", NHibernateUtil.Decimal);
				query.AddScalar ("Allocated", NHibernateUtil.Decimal);
				query.AddScalar ("Available", NHibernateUtil.Decimal);

				query.SetParameter ("customer_id", customer);

				return query.DynamicList ();
			}, null);
		}

		public ViewResult CustomersReport ()
		{

			return View (new Search<Customer> ());
		}

		[HttpPost]
		public ActionResult CustomersReport (Search<Customer> search)
		{

			if (ModelState.IsValid) {
				search = GetCustomers (search);
			}

			return PartialView ("_CustomersReport", search);
		}

		Search<Customer> GetCustomers (Search<Customer> search)
		{

			search.Pattern = search.Pattern.Trim ();
			if (string.IsNullOrWhiteSpace (search.Pattern)) {
				var qry = from x in Customer.Queryable
						  orderby x.Name
						  select x;

				search.Total = qry.Count ();
				search.Results = qry.ToList ();
			} else {
				var qry = from x in Customer.Queryable
						  where x.Name.Contains (search.Pattern) ||
							  x.Code.Contains (search.Pattern) ||
							  x.Zone.Contains (search.Pattern)
						  orderby x.Name
						  select x;

				search.Total = qry.Count ();
				search.Results = qry.ToList ();
			}

			return search;
		}

		public ViewResult FiscalDocuments ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "taxpayer";
			ViewBag.EditorTemplate = "TaxpayerSelector";
			ViewBag.Title = Resources.FiscalDocumentsReport;

			ViewBag.FieldId = WebConfig.Store.Taxpayer.Id;
			ViewBag.FieldText = WebConfig.Store.Taxpayer.Name;

			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult FiscalDocuments (string taxpayer, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate.Date.AddDays (1).AddSeconds (-1);
			var query = from x in FiscalDocument.Queryable
						where x.Issuer.Id == taxpayer && x.IsCompleted &&
						((x.Issued >= start && x.Issued <= end) || (x.CancellationDate >= start && x.CancellationDate <= end))
						orderby x.Issued
						select x;

			return PartialView ("_FiscalDocuments", query.ToList ());
		}

		public ViewResult CustomerSalesOrders ()
		{

			ViewBag.EditorField = "customer";
			ViewBag.EditorTemplate = "CustomerSelector";
			ViewBag.Title = Resources.CustomerSalesOrders;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult CustomerSalesOrders (int customer, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var query = from x in SalesOrder.Queryable
						where x.Customer.Id == customer &&
						x.IsCompleted && !x.IsCancelled &&
						x.Date >= start && x.Date <= end
						orderby x.Date
						select x;

			return PartialView ("_CustomerSalesOrders", query.ToList ());
		}

		public ViewResult ProductSalesByCustomer ()
		{

			ViewBag.EditorField = "customer";
			ViewBag.EditorTemplate = "CustomerSelector";
			ViewBag.Title = Resources.ProductSalesByCustomer;
			return View ("SummaryReport", new DateRange ());
		}

		public ActionResult Customer360 ()
		{
			ViewBag.EditorField = "customer";
			ViewBag.EditorTemplate = "CustomerSelector";
			ViewBag.Title = Resources.Customer360;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult Customer360 (int customer)
		{

			var query = from x in SalesOrder.Queryable
						where x.Customer.Id == customer &&
						x.IsCompleted && !x.IsCancelled
						orderby x.Date
						select x;

			return PartialView ("_Customer360", query.ToList ());
		}


		//FIXME: Discount
		[HttpPost]
		public ActionResult ProductSalesByCustomer (int customer, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var query = from x in SalesOrder.Queryable
						from y in x.Details
						where x.Customer.Id == customer &&
						x.IsCompleted && !x.IsCancelled &&
						x.Date >= start && x.Date <= end
						select new {
							SalesOrder = x.Id,
							Code = y.ProductCode,
							Name = y.ProductName,
							Quantity = y.Quantity,
							Price = y.Price,
							ExchangeRate = y.ExchangeRate,
							Discount = y.DiscountRate,
							TaxRate = y.TaxRate,
							IsTaxIncluded = y.IsTaxIncluded
						};
			var items = from x in query.ToList ()
						select new SummaryItem {
							Category = x.SalesOrder.ToString (),
							Id = x.Code,
							Name = x.Name,
							Units = x.Quantity,
							Total = Model.ModelHelpers.Total (x.Quantity, x.Price, x.ExchangeRate, x.Discount, x.TaxRate, x.IsTaxIncluded),
							Subtotal = Model.ModelHelpers.Subtotal (x.Quantity, x.Price, x.ExchangeRate, x.TaxRate, x.IsTaxIncluded)
						};

			return PartialView ("_ProductSalesByCustomer", items);
		}

		public ViewResult ProductSalesByModel ()
		{

			ViewBag.EditorField = "productModel";
			ViewBag.EditorTemplate = "ProductModelSelector";
			ViewBag.Title = Resources.ProductSalesByModel;
			return View ("SummaryReport", new DateRange ());
		}

		//FIXME: Discount
		[HttpPost]
		public ActionResult ProductSalesByModel (string productModel, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var query = from x in SalesOrder.Queryable
						from y in x.Details
						where x.IsCompleted && !x.IsCancelled &&
						x.Date >= start && x.Date <= end &&
						y.Product.Model.Contains (productModel)
						orderby y.ProductName
						select new {
							Model = y.Product.Model,
							Brand = y.Product.Brand,
							Code = y.Product.Code,
							Name = y.Product.Name,
							Quantity = y.Quantity,
							Price = y.Price,
							ExchangeRate = y.ExchangeRate,
							Discount = y.DiscountRate,
							TaxRate = y.TaxRate,
							IsTaxIncluded = y.IsTaxIncluded
						};
			var items = from x in query.ToList ()
						group x by new { x.Model, x.Brand, x.Code, x.Name } into g
						select new SummaryItem {
							Id = g.Key.Brand,
							Category = g.Key.Model,
							Code = g.Key.Code,
							Name = g.Key.Name,
							Units = g.Sum (y => y.Quantity),
							Total = g.Sum (y => Model.ModelHelpers.Total (y.Quantity, y.Price, y.ExchangeRate, y.Discount, y.TaxRate, y.IsTaxIncluded)),
							Subtotal = g.Sum (y => Model.ModelHelpers.Subtotal (y.Quantity, y.Price, y.ExchangeRate, y.TaxRate, y.IsTaxIncluded))
						};

			return PartialView ("_ProductSalesByCategory", items);
		}

		public ViewResult ProductSalesByBrand ()
		{

			ViewBag.EditorField = "brand";
			ViewBag.EditorTemplate = "ProductBrandSelector";
			ViewBag.Title = Resources.ProductSalesByBrand;
			return View ("SummaryReport", new DateRange ());
		}

		//FIXME: Discount
		[HttpPost]
		public ActionResult ProductSalesByBrand (string brand, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var query = from x in SalesOrder.Queryable
						from y in x.Details
						where x.IsCompleted && !x.IsCancelled &&
						x.Date >= start && x.Date <= end &&
						y.Product.Brand.Contains (brand)
						orderby y.ProductName
						select new {
							Model = y.Product.Model,
							Brand = y.Product.Brand,
							Code = y.Product.Code,
							Name = y.Product.Name,
							Quantity = y.Quantity,
							Price = y.Price,
							ExchangeRate = y.ExchangeRate,
							Discount = y.DiscountRate,
							TaxRate = y.TaxRate,
							IsTaxIncluded = y.IsTaxIncluded
						};
			var items = from x in query.ToList ()
						group x by new { x.Model, x.Brand, x.Code, x.Name } into g
						select new SummaryItem {
							Id = g.Key.Brand,
							Category = g.Key.Model,
							Code = g.Key.Code,
							Name = g.Key.Name,
							Units = g.Sum (y => y.Quantity),
							Total = g.Sum (y => Model.ModelHelpers.Total (y.Quantity, y.Price, y.ExchangeRate, y.Discount, y.TaxRate, y.IsTaxIncluded)),
							Subtotal = g.Sum (y => Model.ModelHelpers.Subtotal (y.Quantity, y.Price, y.ExchangeRate, y.TaxRate, y.IsTaxIncluded))
						};

			return PartialView ("_ProductSalesByCategory", items);
		}

		public ViewResult SalesBySalesPerson ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.SalesBySalesPerson;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult SalesBySalesPerson (int store, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT salesperson SalesPersonId, first_name FirstName, last_name LastName,
							SUM(quantity) Units,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) / IF(tax_included = 0, 1, 1 + tax_rate), 2)) Subtotal,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) * IF(tax_included = 0, 1 + tax_rate, 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN employee e ON m.salesperson = e.employee_id
						WHERE m.store = :store AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY salesperson, first_name, last_name";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", start)
					.SetParameter ("end", end)
					.SetParameter ("store", store)
					.DynamicList ();
			}, null);

			return PartialView ("_SalesBySalesPerson", items);
		}

		public ActionResult DownloadCSV ()
		{
			var range = new DateRange ();
			ViewBag.Title = Resources.DownloadCSVFiles;
			return View (range);
		}

		[HttpPost]
		public ActionResult DownloadCSV (DateRange range)
		{
			var action = Request ["action"];
			switch (action) {
			case "purchases":
				return PurchasesCsv (range);
			case "payments":
				return PaymentsCsv (range);
			case "quotes":
				return SalesQuoteCsv (range);
			case "commissions":
				return CommissionsCsv (range);
			case "expenses":
				return ExpensesCsv (range);
			default:
				return SalesCsv (range);
			}
		}

		[HttpPost]
		public ActionResult SalesCsv (DateRange range)
		{
			string sql = @"
				SELECT
					sales_order SalesOrderId, 
					CAST(sale_date AS CHAR) AS SalesDate,
					sales_order_detail SalesOrderDetailId, 
					p.product_id ProductId,
					p.code ProductCode,
					p.name ProductName,
					t.so_product_code SalesProductCode,
					t.so_product_name SalesProductName,
					IFNULL(um.symbol, um.name) Unit,
					quantity Quantity,
					price Price,
					subtotal Subtotal,
					ROUND(t.discount_rate, 4) Discount,
					total_amount TotalAmount,
					if(p.stockable = 1 , w.name, 'PRODUCCIÓN') Warehouse,
					t.cost Cost,
					c.name CustomerName,
					s.name StoreName,
					e.nickname Creator,
					sp.nickname SalesPerson,
					IF(payment_terms = 0, 'Contado', 'Crédito') PaymentTerms,
					IF(paid = 1, 'Pagado', 'A saldar') PaymentStatus,
					transaction_type TransactionType
				FROM
				(SELECT so.sales_order_id sales_order,
					so.store,
					so.customer,
					so.creator,
					so.salesperson,
					sod.warehouse,
					sod.sales_order_detail_id sales_order_detail,
					sod.product,
					sod.product_code so_product_code,
					sod.product_name so_product_name,
					so.`date` sale_date,
					so.creation_time,
					so.modification_time,
					so.paid,
					so.payment_terms,
					'SalesOrder' transaction_type,
					sod.cost,
					sod.discount_rate,
					sod.price,
					ROUND(CAST(sod.price * (1 - sod.discount_rate) AS DECIMAL(18, 7)), 2) total_amount,
					sod.quantity,
					ROUND(CAST((sod.quantity * sod.price * (1 - sod.discount_rate)) AS DECIMAL(18, 7)), 2) subtotal
				FROM sales_order so
				INNER JOIN sales_order_detail sod ON so.sales_order_id = sod.sales_order
				WHERE (date(so.`date`) BETWEEN :start AND :end)
					AND so.completed = 1 AND so.cancelled = 0
				UNION
				SELECT so.sales_order_id,
					so.store,
					so.customer,
					so.creator,
					so.salesperson,
					sod.warehouse,
					sod.sales_order_detail_id sales_order_detail,
					sod.product,
					sod.product_code so_product_code,
					sod.product_name so_product_name,
					cr.`date`,
					cr.creation_time,
					cr.modification_time,
					so.paid,
					so.payment_terms,
					'Refund' transaction_type,
					sod.cost,
					sod.discount_rate,
					sod.price,
					ROUND(CAST(crd.price * (1 - crd.discount) AS DECIMAL(18, 7)), 2) total_amount,
					crd.quantity,
					-ROUND(CAST((crd.quantity * crd.price * (1 - crd.discount)) AS DECIMAL(18, 7)), 2) subtotal
				FROM customer_refund_detail crd
				JOIN customer_refund cr ON crd.customer_refund = cr.customer_refund_id
				JOIN sales_order_detail sod ON crd.sales_order_detail = sod.sales_order_detail_id
				JOIN sales_order so ON sod.sales_order = so.sales_order_id
				WHERE cr.completed = 1 AND cr.cancelled = 0
					AND (date(cr.`date`) BETWEEN :start AND :end)) AS t
				JOIN store s ON t.store = s.store_id
				JOIN employee e ON t.creator = e.employee_id
				JOIN product p ON t.product = p.product_id
				JOIN sat_unit_of_measurement um ON p.unit_of_measurement = um.sat_unit_of_measurement_id
				LEFT JOIN customer c ON t.customer = c.customer_id
				LEFT JOIN employee sp ON t.salesperson = sp.employee_id
				LEFT JOIN warehouse w ON t.warehouse = w.warehouse_id
				WHERE quantity > 0
				ORDER BY sale_date DESC
			";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", range.StartDate)
					.SetParameter ("end", range.EndDate)
					.DynamicList ();
			}, null);

			var bytes = Encoding.UTF8.GetBytes (BuildCsv (items));
			return File (bytes, "text/csv", "sales.csv");
		}

		[HttpPost]
		public ActionResult SalesQuoteCsv (DateRange range)
		{
			string sql = @"
				SELECT
					sq.sales_quote_id SalesQuoteId,
					CAST(sq.`date` AS CHAR) AS QuoteDate,
					sqd.sales_quote_detail_id SalesQuoteDetailId,
					p.product_id ProductId,
					p.code ProductCode,
					p.name ProductName,
					sqd.product_code QuoteProductCode,
					sqd.product_name QuoteProductName,
					IFNULL(um.symbol, um.name) Unit,
					sqd.quantity Quantity,
					sqd.price + sqd.price_adjustment Price,
					ROUND(CAST(sqd.quantity * (sqd.price + sqd.price_adjustment) * (1 - sqd.discount_rate) AS DECIMAL(18, 7)), 2) Subtotal,
					ROUND(sqd.discount_rate, 4) Discount,
					ROUND(CAST((sqd.price + sqd.price_adjustment) * (1 - sqd.discount_rate) AS DECIMAL(18, 7)), 2) TotalAmount,
					c.name CustomerName,
					s.name StoreName,
					e.nickname Creator,
					sp.nickname SalesPerson,
					IF(sq.payment_terms = 0, 'Contado', 'Crédito') PaymentTerms,
					so.sales_orders_count SalesOrdersCount,
					so.first_sales_order FirstSalesOrderId,
					CAST(so.first_sales_order_date AS CHAR) FirstSalesOrderDate,
					so.last_sales_order LastSalesOrderId,
					CAST(so.last_sales_order_date AS CHAR) LastSalesOrderDate
				FROM sales_quote sq
				JOIN sales_quote_detail sqd ON sq.sales_quote_id = sqd.sales_quote
				JOIN store s ON sq.store = s.store_id
				JOIN employee e ON sq.creator = e.employee_id
				JOIN product p ON sqd.product = p.product_id
				JOIN sat_unit_of_measurement um ON p.unit_of_measurement = um.sat_unit_of_measurement_id
				LEFT JOIN customer c ON sq.customer = c.customer_id
				LEFT JOIN employee sp ON sq.salesperson = sp.employee_id
				LEFT JOIN
					(SELECT sales_quote,
						MIN(sales_order_id) first_sales_order,
						MIN(`date`) first_sales_order_date,
						MAX(sales_order_id) last_sales_order,
						MAX(`date`) last_sales_order_date,
						COUNT(*) sales_orders_count
					FROM sales_order
					WHERE sales_quote IS NOT NULL AND completed = 1 AND cancelled = 0
					GROUP BY sales_quote) so ON so.sales_quote = sq.sales_quote_id
				WHERE sq.completed = 1 AND sq.cancelled = 0
					AND (date(sq.`date`) BETWEEN :start AND :end)
					AND sqd.quantity > 0
				ORDER BY sq.`date` DESC
			";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", range.StartDate)
					.SetParameter ("end", range.EndDate)
					.DynamicList ();
			}, null);

			var bytes = Encoding.UTF8.GetBytes (BuildCsv (items));
			return File (bytes, "text/csv", "sales_quotes.csv");
		}

		[HttpPost]
		public ActionResult PurchasesCsv (DateRange range)
		{
			string sql = @"
				SELECT
					po.purchase_order_id PurchaseOrderId,
					s.name Supplier,
					po.comment Comment,
					p.product_id ProductId,
					p.code ProductCode,
					p.name ProductName,
					pod.product_code PurchaseProductCode,
					pod.product_name PurchaseProductName,
					pod.quantity Quantity,
					pod.price Price,
					w.name Warehouse,
					pr.purchase_request_id PurchaseRequestId,
					IF(pr.completed = 1, CAST(pr.modification_time AS CHAR), NULL) PurchaseRequestIdDate,
					r.nickname Requester,
					CAST(po.modification_time AS CHAR) PurchaseDate,
					c.nickname Purchaser,
					IF(ir.completed = 1, CAST(ir.modification_time AS CHAR), NULL) InventoryReceiptDate,
					IF(ir.completed = 1, ire.nickname, NULL) Recipient,
					ROUND(pod.quantity * pod.price, 2) TotalAmount
				FROM purchase_order po
				JOIN purchase_order_detail pod ON po.purchase_order_id = pod.purchase_order
				JOIN supplier s ON po.supplier = s.supplier_id
				JOIN product p ON pod.product = p.product_id
				LEFT JOIN employee c ON po.creator = c.employee_id
				LEFT JOIN warehouse w ON pod.warehouse = w.warehouse_id
				LEFT JOIN purchase_request_detail prd ON pod.purchase_request_detail = prd.purchase_request_detail_id
				LEFT JOIN purchase_request pr ON prd.purchase_request = pr.purchase_request_id
				LEFT JOIN inventory_receipt_detail ird ON ird.purchase_order_detail = pod.purchase_order_detail_id
				LEFT JOIN inventory_receipt ir ON ird.receipt = ir.inventory_receipt_id
				LEFT JOIN employee r ON pr.creator = r.employee_id
				LEFT JOIN employee ire ON ir.updater = ire.employee_id
				WHERE po.completed = 1 AND po.cancelled = 0
						AND DATE(po.modification_time) BETWEEN :start AND :end
				ORDER BY po.purchase_order_id DESC
			";
			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.SetParameter ("start", range.StartDate);
				query.SetParameter ("end", range.EndDate);

				return query.DynamicList ();
			}, null);

			var bytes = Encoding.UTF8.GetBytes (BuildCsv (items));
			return File (bytes, "text/csv", "purchases.csv");
		}

		[HttpPost]
		public ActionResult CommissionsCsv (DateRange range)
		{
			var BIGQUERY = GetCommissionDetailsSQLQuery ();
			string sql = @"SELECT t.*, e.nickname SalesPersonName
				FROM (BIGQUERY) AS t
				LEFT JOIN employee e ON t.SalesPerson = e.employee_id
				ORDER BY t.PaidStatus DESC";

			sql = sql.Replace ("BIGQUERY", BIGQUERY);
			sql = sql.Replace ("WHERE_SALESPERSON", "IN (SELECT employee FROM commission_agent)");

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("SalesOrderDetail", NHibernateUtil.Int32);
				query.AddScalar ("SalesPerson", NHibernateUtil.Int32);
				query.AddScalar ("SalesPersonName", NHibernateUtil.String);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("OrderDate", NHibernateUtil.DateTime);
				query.AddScalar ("PaymentDate", NHibernateUtil.DateTime);
				query.AddScalar ("Label", NHibernateUtil.String);
				query.AddScalar ("ProductId", NHibernateUtil.Int32);
				query.AddScalar ("ProductName", NHibernateUtil.String);
				query.AddScalar ("TotalDetail", NHibernateUtil.Decimal);
				query.AddScalar ("CommissionRate", NHibernateUtil.String);
				query.AddScalar ("Commission", NHibernateUtil.Decimal);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);
				query.AddScalar ("Price", NHibernateUtil.Decimal);
				query.AddScalar ("Participation", NHibernateUtil.String);
				query.AddScalar ("Movement", NHibernateUtil.String);
				query.AddScalar ("Paid", NHibernateUtil.String);
				// query.AddScalar ("PaidStatus", NHibernateUtil.Boolean);
				// query.AddScalar ("Payable", NHibernateUtil.Boolean);

				query.SetDateTime ("start", range.StartDate);
				query.SetDateTime ("end", range.EndDate);

				return query.DynamicList ();
			}, null);

			var bytes = Encoding.UTF8.GetBytes (BuildCsv (items));
			return File (bytes, "text/csv", "commissions.csv");
		}

		[HttpPost]
		public ActionResult ExpensesCsv (DateRange range)
		{
			string sql = @"
				SELECT
					s.code StoreCode,
					s.name StoreName,
					ev.expense_voucher_id ExpenseVoucherId,
					CAST(ev.`date` AS CHAR) ExpenseDate,
					evd.expense_voucher_detail_id ExpenseVoucherDetailId,
					e.expense Expense,
					evd.amount Amount,
					evd.comment DetailComment,
					ev.comment VoucherComment,
					ev.cash_session CashSessionId,
					c.nickname Creator
				FROM expense_voucher ev
				JOIN expense_voucher_detail evd ON ev.expense_voucher_id = evd.expense_voucher
				JOIN store s ON ev.store = s.store_id
				LEFT JOIN expenses e ON evd.expense = e.expense_id
				LEFT JOIN employee c ON ev.creator = c.employee_id
				WHERE ev.completed = 1 AND ev.cancelled = 0
					AND DATE(ev.`date`) BETWEEN :start AND :end
				ORDER BY s.name, ev.`date`, ev.expense_voucher_id
			";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", range.StartDate)
					.SetParameter ("end", range.EndDate)
					.DynamicList ();
			}, null);

			var bytes = Encoding.UTF8.GetBytes (BuildCsv (items));
			return File (bytes, "text/csv", "expenses.csv");
		}

		[HttpPost]
		public ActionResult PaymentsCsv (DateRange range)
		{
			var payments = new List<CustomerPayment> {
				CustomerPayment.Find(1000),
				CustomerPayment.Find(1001),
				CustomerPayment.Find(1002),
			};

			var sb = new System.Text.StringBuilder ();
			sb.AppendLine ("Id,Nombre,Edad"); // encabezados
			foreach (var u in payments) {
				sb.AppendLine ($"{u.Id},{u.ModificationTime} , {u.Creator.Nickname}");
			}
			var bytes = Encoding.UTF8.GetBytes (sb.ToString ());
			return File (bytes, "text/csv", "payments.csv");
		}

		public static string BuildCsv (IList<dynamic> items)
		{
			bool header = false;
			var sb = new System.Text.StringBuilder ();

			foreach (IDictionary<string, object> row in items) {
				if (!header) {
					sb.AppendLine (EncodeRow (row.Keys));
					header = true;
				}
				sb.AppendLine (EncodeRow (row.Values));
			}

			return sb.ToString ();
		}

		public static string EncodeRow (IEnumerable<object> columns)
		{
			return string.Join (",", columns.Select (c => {
				if (c == null) return string.Empty;
				var cell = c.ToString ();
				// Escape internal double quotes by doubling them, and wrap if it contains a comma, quote, or newline
				if (cell.Contains (",") || cell.Contains ("\"") || cell.Contains ("\n") || cell.Contains ("\r")) {
					return $"\"{cell.Replace ("\"", "\"\"")}\"";
				}
				return cell;
			}));
		}

		public ViewResult WarehouseReStock ()
		{

			return View ();
		}

		[HttpPost]
		public ActionResult WarehouseReStock (int warehouse)
		{

			int frequency_pivot_weeks = 20;
			string sql = @"

				/* DROP TABLE IF EXISTS abc_classification;
				CREATE TABLE abc_classification AS
				SELECT 	p.product_id,
							p.name product, 
							w.name warehouse,
							w.warehouse_id warehouse_id, 
							COUNT(t1.product) orders, 
							SUM(t1.quantity) quantity, 
							SUM(t1.total) sales,
							SUM(t1.total) * 100 / SUM(SUM(t1.total)) OVER(PARTITION BY t1.warehouse) percentage_sales,
							SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / 
									SUM(SUM(t1.total)) OVER(PARTITION BY t1.warehouse) percentage_sales_accumulation,
							SUM(SUM(t1.total)) OVER(PARTITION BY t1.warehouse) sales_by_store,
							CASE 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .5 THEN 'AA' 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .8 THEN 'A' 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .95 THEN 'B' 
								ELSE 'C' END AS ABC,
											CASE 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .5 THEN 0.95 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .8 THEN 0.9
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .95 THEN 0.8 
								ELSE 0.7 END AS service_level,
								CASE 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .5 THEN 1.645 
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .8 THEN 1.282
								WHEN SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse ORDER BY SUM(t1.total) DESC) / SUM(SUM(t1.total)) OVER (PARTITION BY t1.warehouse) <= .95 THEN 0.842 
								ELSE 0.524 END AS z_value
				FROM (
				SELECT so.date, sod.product, sod.warehouse ,sod.quantity, ROUND(sod.price * (1 - sod.discount_rate),2) price, 
				ROUND(sod.price * (1 - sod.discount_rate) * (sod.quantity - IFNULL(r.quantity, 0)),2) total
				FROM sales_order_detail sod
				JOIN sales_order so ON sod.sales_order = so.sales_order_id
				LEFT JOIN (SELECT crd.sales_order_detail, SUM(crd.quantity) quantity
								FROM customer_refund_detail crd 
								JOIN customer_refund cr ON crd.customer_refund = cr.customer_refund_id
								WHERE cr.completed = 1 AND cr.cancelled = 0
								-- AND DATE(cr.date) BETWEEN '2025-01-01' AND '2025-12-31'
								AND DATE(cr.date) >= DATE_SUB(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 12 MONTH) 
								AND DATE(cr.date) < DATE_FORMAT(CURDATE(), '%Y-%m-01')
								GROUP BY crd.sales_order_detail) AS r
								ON r.sales_order_detail = sod.sales_order_detail_id
				WHERE so.completed = 1 AND so.cancelled = 0 
				AND DATE(so.date) >= DATE_SUB(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 12 MONTH) 
								AND DATE(so.date) < DATE_FORMAT(CURDATE(), '%Y-%m-01')
				AND sod.quantity - IFNULL(r.quantity,0) > 0
				) AS t1
				LEFT JOIN warehouse w ON t1.warehouse = w.warehouse_id
				JOIN product p ON t1.product = p.product_id
				GROUP BY t1.product, t1.warehouse
				ORDER BY t1.warehouse, SUM(t1.total) DESC;

				ALTER TABLE abc_classification ADD CONSTRAINT unique_product_warehouse UNIQUE (product_id, warehouse_id); 

				DROP TABLE if EXISTS product_cost;
				CREATE TABLE product_cost as
				SELECT p.code, p.product_id, p.name product_name, s.name unit_of_measure, 
				ROUND((SUM(pod.price * pod.quantity))/SUM(pod.quantity),2) unitary_cost
				FROM purchase_order po
				JOIN purchase_order_detail pod ON po.purchase_order_id = pod.purchase_order
				JOIN product p ON pod.product = p.product_id
				JOIN sat_unit_of_measurement s ON p.unit_of_measurement = s.sat_unit_of_measurement_id
				WHERE date(po.creation_time) BETWEEN '2025-01-01' AND '2025-12-31'
				GROUP BY pod.product
				ORDER BY MAX(po.creation_time) DESC;
				ALTER TABLE product_cost ADD PRIMARY KEY (product_id);


				DROP TABLE IF EXISTS lead_time_purchase;
				CREATE TABLE lead_time_purchase as
				SELECT ird.product product_id, p.name, ir.warehouse warehouse_id, 
				-- AVG( IFNULL(pr.modification_time, DATE_SUB(ir.modification_time, INTERVAL 3 DAY) )) pr_date_avg, 
				ROUND(AVG(DATEDIFF(ir.modification_time,po.modification_time))/7.0,2) as lead_time,
				ROUND(STDDEV_SAMP(DATEDIFF(ir.modification_time, po.modification_time))/7.0,2) AS standard_deviation_lead_time,
				COUNT(po.purchase_order_id) count_purchases, COUNT(ir.inventory_receipt_id) count_inventory_entries,
				3.0 AS purchasing_cost,
				1.0 AS holding_annual_cost,
				0.5 AS annual_rate
				FROM inventory_receipt ir
				JOIN inventory_receipt_detail ird ON ird.receipt = ir.inventory_receipt_id
				LEFT JOIN abc_classification c ON ird.product = c.product_id AND ir.warehouse = c.warehouse_id
				LEFT JOIN purchase_order_detail pod ON ird.purchase_order_detail = pod.purchase_order_detail_id
				LEFT JOIN purchase_order po ON pod.purchase_order = po.purchase_order_id
				LEFT JOIN purchase_request_detail prd ON pod.purchase_request_detail = prd.purchase_request_detail_id
				LEFT JOIN purchase_request pr ON prd.purchase_request = pr.purchase_request_id
				JOIN product p ON ird.product = p.product_id
				WHERE date(ir.modification_time) BETWEEN '2025-01-01' AND '2025-12-31'
				AND ir.completed = 1 AND ir.cancelled = 0
				GROUP BY product_id, warehouse_id
				ORDER BY lead_time DESC;
				ALTER TABLE lead_time_purchase ADD CONSTRAINT unique_product_warehouse UNIQUE (product_id, warehouse_id); 
				*/

				SELECT 
				 c.warehouse WarehouseId, w.name WarehouseName,
				 c.product ProductId
				, p.name ProductName, p.code ProductCode
				 ,IFNULL(ltp.annual_rate,0) AnnualRate
				 ,IFNULL(ltp.purchasing_cost,0) PurchasingCost
				 , IFNULL(m.name, '**REQUIRED**') UnitOfMeasure
				 , IFNULL(ltp.holding_annual_cost,0) HoldingAnnualCost
				, IFNULL(pc.unitary_cost,0) WeightedCost
				,  COUNT(sold) AS WeeksDemand
				, ROUND(SUM(sold)/COUNT(*),2) AS AverageWeekDemand
				, SUM(sold) AS TotalYearDemand
				, IFNULL(abc.ABC, 'N/A') ABC
				, IFNULL(abc.service_level,0) ServiceLevel
				, IFNULL(ltp.lead_time, 0) AS LeadTime
				, IFNULL(ltp.standard_deviation_lead_time,0) StandardDeviationLeadTime
				, IFNULL(z_value,0) ZValue
				 , IFNULL(count_purchases,0) PurchasesCount
				 , count_inventory_entries InventoryEntriesCount
				 , ROUND(SUM(sold) * unitary_cost) AS TotalWeightedCostDemand
				 , ROUND(STDDEV_SAMP(sold),2) StandardDeviationWeekly
				 , ROUND(STDDEV_SAMP(sold)/AVG(sold),2) AS CV
				 , IF(COUNT(*) > :fpw,'CONTINUO','INTERMITENTE') Demand
				 ,ltp.lead_time
				 , ROUND(ltp.lead_time * (SUM(sold)/COUNT(*)) * IF(COUNT(*) > :fpw, 1, COUNT(*)/52.0),2) AS DemandLeadTime
				 , IF(COUNT(*) > :fpw, ROUND((SUM(sold)/COUNT(*))*52,2) ,SUM(sold)) AS AnnualDemand
				 , ROUND(STDDEV_SAMP(sold) * SQRT(ltp.lead_time) * IF(COUNT(*) > :fpw, 1 , COUNT(*)/52.0 ),2) AS StandardDeviationLeadTimeDemand
				 , ROUND(IFNULL(z_value * STDDEV_SAMP(sold) * SQRT(ltp.lead_time) * IF(COUNT(*) > :fpw, 1 , COUNT(*)/52.0 ) ,0) ,2) AS SafetyStock
				 , ROUND(IFNULL(z_value * STDDEV_SAMP(sold) * SQRT(ltp.lead_time) * IF(COUNT(*) > :fpw, 1 , COUNT(*)/52.0 ) ,0) + 
				    (STDDEV_SAMP(sold) * SQRT(ltp.lead_time) * IF(COUNT(*) > :fpw, 1 , COUNT(*)/52 )),2) AS ReorderPoint
				 , ROUND(SQRT(2*IF(COUNT(*) > :fpw, ROUND((SUM(sold)/COUNT(*))*52,2) ,SUM(sold))*ltp.purchasing_cost/holding_annual_cost),2) AS EconomicOrderQuantity
				 , ROUND(SQRT(IFNULL(abc.service_level,0)*2*IF(COUNT(*) > :fpw, ROUND((SUM(sold)/COUNT(*))*52,2) ,SUM(sold))*ltp.purchasing_cost/holding_annual_cost),2) AS AdjustedEOQ
				 , stock
				 , IF(ROUND(SQRT(IFNULL(abc.service_level,0)*2*IF(COUNT(*) > :fpw, ROUND((SUM(sold)/COUNT(*))*52,2) ,SUM(sold))*ltp.purchasing_cost/holding_annual_cost),2) > stock, 'order', '' ) AS OrderNow
				 , ROUND(stock * pc.unitary_cost,2) AS CurrentInventoryWeightedCost
				FROM 
					(SELECT lst.warehouse, lst.product, YEAR(lst.date) AS yr, WEEK(lst.date) AS wk, 
					CONCAT( YEAR(lst.date),'-', WEEK(lst.date)) AS txt, - SUM(lst.quantity) sold, COUNT(*) orders
					FROM lot_serial_tracking lst
					WHERE lst.source IN(1,2) AND DATE(lst.date) BETWEEN '2025-01-01' AND '2025-12-31'
					GROUP BY lst.product, lst.warehouse, WEEK(lst.date), YEAR(lst.date)
					ORDER BY lst.warehouse, lst.product, WEEK(lst.date), YEAR(lst.date)) AS c
				LEFT JOIN (SELECT l.warehouse, l.product, SUM(l.quantity) stock
								FROM lot_serial_tracking l GROUP BY l.warehouse, l.product) AS s ON c.product = s.product AND c.warehouse = s.warehouse
				LEFT JOIN abc_classification abc ON c.warehouse = abc.warehouse_id AND c.product = abc.product_id
				LEFT JOIN product_cost pc ON c.product = pc.product_id
				LEFT JOIN lead_time_purchase ltp ON ltp.warehouse_id = c.warehouse AND ltp.product_id = c.product
				JOIN product p ON c.product = p.product_id
				LEFT JOIN sat_unit_of_measurement m ON m.sat_unit_of_measurement_id = p.unit_of_measurement
				JOIN warehouse w ON c.warehouse = w.warehouse_id
				WHERE w.warehouse_id = :warehouse 
				GROUP BY c.warehouse, c.product
				ORDER BY c.warehouse
				 , abc.service_level desc;
					";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetInt32 ("warehouse", warehouse)
					.SetInt32 ("fpw", frequency_pivot_weeks)
					.DynamicList ();
			}, null);

			return PartialView ("_WarehouseReStock", items);
		}

		public ViewResult SalesByCustomer ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.SalesByCustomer;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult SalesByCustomer (int store, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT customer CustomerId, name Customer,
							SUM(quantity) Units,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) / IF(tax_included = 0, 1, 1 + tax_rate), 2)) Subtotal,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) * IF(tax_included = 0, 1 + tax_rate, 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN customer c ON m.customer = c.customer_id
						WHERE m.store = :store AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY customer";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", start)
					.SetParameter ("end", end)
					.SetParameter ("store", store)
					.DynamicList ();
			}, null);

			return PartialView ("_SalesByCustomer", items);
		}

		public ViewResult SalesByProduct ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.SalesByProduct;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange (DateTime.Now, DateTime.Now));
		}

		[HttpPost]
		public ActionResult SalesByProduct (int store, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT product ProductId, p.code Code, p.model Model, p.name Product,
							SUM(quantity) Units,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(quantity * price * d.exchange_rate * (1 - discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN product p ON d.product = p.product_id
						WHERE m.store = :store AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY product";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				return session.CreateSQLQuery (sql)
					.SetParameter ("start", start)
					.SetParameter ("end", end)
					.SetParameter ("store", store)
					.DynamicList ();
			}, null);

			return PartialView ("_SalesByProduct", items);
		}

		public ViewResult SalesPersonOrders ()
		{

			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.SalesPersonOrders;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult SalesPersonOrders (int employee, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT sales_order SalesOrder, date Date, name Customer,
							GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
								FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
								WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail_id) SEPARATOR ' ') Invoices,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN customer c ON m.customer = c.customer_id
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY sales_order";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);
				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			return PartialView ("_SalesPersonOrders", items);
		}

		public ViewResult CommissionsBySalesPerson ()
		{

			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.CommissionsBySalesPerson;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult CommissionsBySalesPerson (int? employee, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string WHERE_SALESPERSON = employee.HasValue ? " = " + employee.Value : "IN (SELECT employee FROM commission_agent)";
			string sql = GetCommissionDetailsSQLQuery ();

			sql = sql.Replace ("WHERE_SALESPERSON", WHERE_SALESPERSON);

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("SalesOrderDetail", NHibernateUtil.Int32);
				query.AddScalar ("SalesPerson", NHibernateUtil.Int32);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("OrderDate", NHibernateUtil.DateTime);
				query.AddScalar ("PaymentDate", NHibernateUtil.DateTime);
				query.AddScalar ("Label", NHibernateUtil.String);
				query.AddScalar ("ProductName", NHibernateUtil.String);
				query.AddScalar ("TotalDetail", NHibernateUtil.Decimal);
				query.AddScalar ("CommissionRate", NHibernateUtil.String);
				query.AddScalar ("Commission", NHibernateUtil.Decimal);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);
				query.AddScalar ("Price", NHibernateUtil.Decimal);
				query.AddScalar ("Participation", NHibernateUtil.String);
				query.AddScalar ("Movement", NHibernateUtil.String);
				query.AddScalar ("Paid", NHibernateUtil.String);
				query.AddScalar ("PaidStatus", NHibernateUtil.Boolean);
				query.AddScalar ("Payable", NHibernateUtil.Boolean);
				query.AddScalar ("ProductId", NHibernateUtil.Int32);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);

				return query.DynamicList ();
			}, null);

			var item = new CommissionTicketViewModel {
				DateRange = dates,
				Details = items,
				CommissionAgent = employee.HasValue ?
					MBEQueryable.IQEmployees.Where (x => x.Id == employee.Value).Single () : null,
				Store = MBEQueryable.IQStores.Single (x => x.Id == Int32.Parse (WebConfig.DefaultStore))
			};

			return PartialView ("_CommissionsBySalesPerson", item);
		}

		[HttpPost]
		public ActionResult PrintCommissionTicket (int? agent, DateRange dateRange)
		{
			var model = new CommissionTicketViewModel ();
			var BIGQUERY = GetCommissionDetailsSQLQuery ();
			var start = dateRange.StartDate;
			var end = dateRange.EndDate;
			var WHERE_SALESPERSON = agent.HasValue ? " = " + agent.Value : "IN (SELECT employee FROM commission_agent)";
			BIGQUERY = BIGQUERY.Replace ("WHERE_SALESPERSON", WHERE_SALESPERSON);
			var qry = @"SELECT Label, ROUND(SUM(Commission),2) CommissionByLabel
				    FROM (BIGQUERY) AS T1
				    GROUP BY Label";

			qry = qry.Replace ("BIGQUERY", BIGQUERY);

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (qry);

				query.AddScalar ("Label", NHibernateUtil.String);
				query.AddScalar ("CommissionByLabel", NHibernateUtil.Decimal);

				query.SetParameter ("start", start);
				query.SetParameter ("end", end);

				return query.DynamicList ();
			}, null);

			model.DateRange = dateRange;
			model.Store = WebConfig.Store;
			model.CommissionAgent = agent.HasValue ? MBEQueryable.IQEmployees.Where (x => x.Id == agent.Value).Single () : null;
			model.Details = items;

			return PdfTicketView ("CommissionAgentTicket", model);


		}

		public ViewResult SalesOrderSummary ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.SalesOrderSummary;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange ());
		}


		[HttpPost]
		public ActionResult SalesOrderSummary (int store, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT * FROM
					(SELECT date Date, nickname SalesPerson, sales_order_id SalesOrder, m.serial Serial,
						m.payment_terms Terms, m.due_date DueDate, c.name Customer,
						GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
							FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
							WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail_id) SEPARATOR ' ') Invoices,
						SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) TotalEx,
						SUM(ROUND(d.quantity * d.price * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total,
						m.currency Currency
					FROM sales_order m
					INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
					INNER JOIN employee e ON m.salesperson = e.employee_id
					INNER JOIN customer c ON m.customer = c.customer_id
					WHERE m.store = :store AND m.completed = 1 AND m.cancelled = 0 AND
						m.date >= :start AND m.date <= :end
					GROUP BY sales_order_id) AS SalesOrdersSQ
					LEFT JOIN (
						SELECT sod.sales_order SalesOrderId, 
						SUM(ROUND(crd.quantity * crd.price * crd.exchange_rate * (1 - crd.discount) * IF(crd.tax_included = 0, IF(crd.tax_rate > 0, 1 + crd.tax_rate, 1), 1), 2)) RefundEx,
						SUM(ROUND(crd.quantity * crd.price * (1 - crd.discount) * IF(crd.tax_included = 0, IF(crd.tax_rate > 0, 1 + crd.tax_rate, 1), 1), 2)) Refund
						FROM customer_refund_detail crd
						JOIN customer_refund cr on cr.customer_refund_id = crd.customer_refund
						JOIN sales_order_detail sod ON crd.sales_order_detail = sod.sales_order_detail_id
						WHERE cr.cancelled = 0 AND cr.completed = 1
						GROUP BY sod.sales_order 
					) AS TRefunds ON SalesOrdersSQ.SalesOrder = TRefunds.SalesOrderId
					LEFT JOIN (
						SELECT sop.sales_order SalesOrderPayment, SUM(sop.amount) AmountPaid
						FROM sales_order_payment sop
						GROUP BY sop.sales_order
					) AS TPayments ON SalesOrdersSQ.SalesOrder = TPayments.SalesOrderPayment
					
					";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("SalesPerson", NHibernateUtil.String);
				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Serial", NHibernateUtil.Int32);
				query.AddScalar ("Terms", NHibernateUtil.Int32);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("DueDate", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("TotalEx", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);
				query.AddScalar ("Refund", NHibernateUtil.Decimal);
				query.AddScalar ("RefundEx", NHibernateUtil.Decimal);
				query.AddScalar ("AmountPaid", NHibernateUtil.Decimal);
				query.AddScalar ("Currency", NHibernateUtil.Int32);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("store", store);

				return query.DynamicList ();
			}, null);

			return PartialView ("_SalesOrderSummary", items);
		}

		public ViewResult SalesDetailsSummary ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreAllSelector";
			ViewBag.Title = Resources.SalesDetailsSummary;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult SalesDetailsSummary (int store, DateRange dates)
		{
			var start = dates.StartDate;
			var end = dates.EndDate;

			var Store = MBEQueryable.IQStores.SingleOrDefault (x => x.Id == store);

			string WHERE_STORE = Store == null ? string.Empty : " AND t.store = " + Store.Id;

			string sql = @"SELECT
				sales_order SalesOrder, 
				modification_time ModificationTime, 
				sales_order_detail SalesOrderDetail, 
				p.product_id Product,
				product_code ProductCode,
				product_name ProductName,
				quantity Quantity,
				IFNULL(um.symbol, um.name) UnitOfMeasure,
				t.cost Cost,
				if(p.stockable = 1 , w.name, 'PRODUCCIÓN') Warehouse,
				price BasePrice,
				ROUND(t.discount_rate, 4) Discount,
				final_price Price,
				subtotal Subtotal,
				sa.nickname SalesAgent,
				sp.nickname SalesPerson,
				s.name Store,
 				Pagado Paid,
				if(paid = 1 AND modification_time BETWEEN :start AND :end, 'COBRADO EN EL PERÍODO CONSULTADO', '') Received, 
				Terms, 
				Type
				FROM
				(SELECT so.sales_order_id sales_order,
					so.store,
					so.customer,
					so.creator,
					so.salesperson,
					sod.warehouse,
				   sod.sales_order_detail_id sales_order_detail,
				   sod.product AS product_id,
				   sod.product_code,
				   so.modification_time,
				   so.paid,
				   if(so.paid = 1, 'Pagado', 'A saldar') Pagado,
				   if(so.payment_terms = 0, 'Contado', 'Crédito') Terms,
				   'Pedido' Type,
				   sod.product_name,
				   sod.cost,
				   sod.discount_rate,
				   sod.price,
				   ROUND(CAST(sod.price * (1 - sod.discount_rate) AS DECIMAL(18, 7)), 2) final_price,
				   sod.quantity,
				   ROUND(CAST((sod.quantity * sod.price * (1 - sod.discount_rate)) AS DECIMAL(18, 7)), 2) subtotal
				FROM sales_order so
				INNER JOIN sales_order_detail sod ON so.sales_order_id = sod.sales_order
				WHERE so.date BETWEEN :start AND :end
				    AND so.completed = 1
				    AND so.cancelled = 0
				UNION  
				SELECT so.sales_order_id,
					so.store,
					so.customer,
					so.creator,
					so.salesperson,
					sod.warehouse,
					sod.sales_order_detail_id,
					sod.product,
					sod.product_code,
					cr.modification_time,
					so.paid,
					if(so.paid = 1, 'Pagado', 'A saldar'),
					if(so.payment_terms = 0, 'Contado', 'Crédito'),
					'Devolución' Tipo,
					sod.product_name,
					sod.cost,
					sod.discount_rate,
					sod.price,
					ROUND(CAST(crd.price * (1 - crd.discount) AS DECIMAL(18, 7)), 2),
					crd.quantity,
					-ROUND(CAST((crd.quantity * crd.price * (1 - crd.discount)) AS DECIMAL(18, 7)), 2)
				 FROM customer_refund_detail crd
				JOIN customer_refund cr ON crd.customer_refund = cr.customer_refund_id
				JOIN sales_order_detail sod ON crd.sales_order_detail = sod.sales_order_detail_id
				JOIN sales_order so ON sod.sales_order = so.sales_order_id
				WHERE cr.completed = 1 AND cr.cancelled = 0
				AND cr.date BETWEEN :start AND :end) AS t
				LEFT JOIN customer c ON t.customer = c.customer_id
				LEFT JOIN employee sa ON c.salesperson = sa.employee_id
				LEFT JOIN employee sp ON t.salesperson = sp.employee_id
				JOIN store s ON t.store = s.store_id
				LEFT JOIN product p ON t.product_id = p.product_id
				JOIN sat_unit_of_measurement um ON p.unit_of_measurement = um.sat_unit_of_measurement_id
				JOIN employee e ON t.creator = e.employee_id
				LEFT JOIN warehouse w ON t.warehouse = w.warehouse_id
				WHERE quantity > 0 WHERE_STORE
				ORDER BY t.warehouse, t.sales_order;";

			sql = sql.Replace ("WHERE_STORE", WHERE_STORE);

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("ModificationTime", NHibernateUtil.DateTime);
				query.AddScalar ("SalesOrderDetail", NHibernateUtil.Int32);
				query.AddScalar ("Product", NHibernateUtil.Int32);
				query.AddScalar ("ProductCode", NHibernateUtil.String);
				query.AddScalar ("ProductName", NHibernateUtil.String);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);
				query.AddScalar ("UnitOfMeasure", NHibernateUtil.String);
				query.AddScalar ("Cost", NHibernateUtil.Decimal);
				query.AddScalar ("Warehouse", NHibernateUtil.String);
				query.AddScalar ("BasePrice", NHibernateUtil.Decimal);
				query.AddScalar ("Discount", NHibernateUtil.Decimal);
				query.AddScalar ("Price", NHibernateUtil.Decimal);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("SalesPerson", NHibernateUtil.String);
				query.AddScalar ("SalesAgent", NHibernateUtil.String);
				query.AddScalar ("Store", NHibernateUtil.String);
				query.AddScalar ("Paid", NHibernateUtil.String);
				query.AddScalar ("Received", NHibernateUtil.String);
				query.AddScalar ("Terms", NHibernateUtil.String);
				query.AddScalar ("Type", NHibernateUtil.String);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);

				return query.DynamicList ();
			}, null);

			return PartialView ("_SalesDetailsSummary", items);
		}
		public ViewResult StoreMovementsSummary ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			ViewBag.EditorField = "store";
			ViewBag.EditorTemplate = "StoreSelector";
			ViewBag.Title = Resources.StoreMovementsSummary;

			ViewBag.FieldId = WebConfig.Store.Id;
			ViewBag.FieldText = WebConfig.Store.Name;

			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult StoreMovementsSummary (int store, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			var summary = new StoreMovementsSummaryViewModel ();
			string sql = @"SELECT Date, SalesPerson, SalesOrder, Serial, Paid, Invoices, Terms, DueDate, Customer, RefundIDs, TotalEx,
						Total, IFNULL(Refund, 0) Refund, IFNULL(RefundEx, 0) RefundEx, IFNULL(AmountPaid, 0) AmountPaid, Currency
						FROM
						(SELECT date Date, nickname SalesPerson, sales_order_id SalesOrder, m.serial Serial, m.paid Paid,
							m.payment_terms Terms, m.due_date DueDate, c.name Customer,
							GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
								FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
								WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail_id) SEPARATOR ' ') Invoices,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) TotalEx,
							SUM(ROUND(d.quantity * d.price * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total,
							m.currency Currency
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN employee e ON m.salesperson = e.employee_id
						INNER JOIN customer c ON m.customer = c.customer_id
						WHERE m.store = :store AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY sales_order_id) AS SalesOrdersSQ
						LEFT JOIN (
							SELECT sod.sales_order SalesOrderId, GROUP_CONCAT(DISTINCT cr.customer_refund_id SEPARATOR ', ' ) RefundIDs,
							SUM(ROUND(crd.quantity * crd.price * crd.exchange_rate * (1 - crd.discount) * IF(crd.tax_included = 0, IF(crd.tax_rate > 0, 1 + crd.tax_rate, 1), 1), 2)) RefundEx,
							SUM(ROUND(crd.quantity * crd.price * (1 - crd.discount) * IF(crd.tax_included = 0, IF(crd.tax_rate > 0, 1 + crd.tax_rate, 1), 1), 2)) Refund
							FROM customer_refund_detail crd
							JOIN customer_refund cr on cr.customer_refund_id = crd.customer_refund
							JOIN sales_order_detail sod ON crd.sales_order_detail = sod.sales_order_detail_id
							WHERE cr.cancelled = 0 AND cr.completed = 1
							GROUP BY sod.sales_order 
						) AS TRefunds ON SalesOrdersSQ.SalesOrder = TRefunds.SalesOrderId
						LEFT JOIN (
							SELECT sop.sales_order SalesOrderPayment, SUM(sop.amount) AmountPaid
							FROM sales_order_payment sop
							GROUP BY sop.sales_order
						) AS TPayments ON SalesOrdersSQ.SalesOrder = TPayments.SalesOrderPayment
					
						";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Date", NHibernateUtil.Date);
				query.AddScalar ("SalesPerson", NHibernateUtil.String);
				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Serial", NHibernateUtil.Int32);
				query.AddScalar ("Terms", NHibernateUtil.Int32);
				query.AddScalar ("Paid", NHibernateUtil.Boolean);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("DueDate", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("RefundIDs", NHibernateUtil.String);
				query.AddScalar ("TotalEx", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);
				query.AddScalar ("Refund", NHibernateUtil.Decimal);
				query.AddScalar ("RefundEx", NHibernateUtil.Decimal);
				query.AddScalar ("AmountPaid", NHibernateUtil.Decimal);
				query.AddScalar ("Currency", NHibernateUtil.Int32);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("store", store);

				return query.DynamicList ();
			}, null);

			summary.SalesOrder = items;
			summary.Expenses = ExpenseVoucher.Queryable.Where (x => x.Store.Id == store
						&& x.IsCompleted && !x.IsCancelled && x.Date > start && x.Date < end).ToList ();
			summary.Payments = CustomerPayment.Queryable.Where (x => x.CashSession.Start < end && x.CashSession.Start > start
										&& x.CashSession.CashDrawer.Store.Id == store
										&& x.PaymentType != PaymentType.CreditNote).ToList ();

			if (Request.IsAjaxRequest ()) {
				return PartialView ("_StoreMovementsSummary", summary);
			}

			return View ("SummaryReport", summary);

		}

		public ViewResult ProductSalesBySalesPerson ()
		{

			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.ProductSalesBySalesPerson;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult ProductSalesBySalesPerson (int employee, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name,
							SUM(quantity) Units,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN product p ON d.product = p.product_id
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY d.product";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("Units", NHibernateUtil.Decimal);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			return PartialView ("_ProductSalesBySalesPerson", items);
		}

		public ViewResult ProductSalesBySalesPersonAndLabel ()
		{

			ViewBag.EditorField = "label";
			ViewBag.EditorTemplate = "LabelSelector";
			ViewBag.Title = Resources.ProductSalesBySalesPersonAndLabel;
			return View ("SalesPersonSummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult ProductSalesBySalesPersonAndLabel (int employee, int? label, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name,
							SUM(quantity) Units,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN product p ON d.product = p.product_id
						JOIN_LABEL
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end WHERE_LABEL
						GROUP BY d.product";

			if (label.HasValue) {
				sql = sql.Replace ("JOIN_LABEL", "INNER JOIN product_label l ON d.product = l.product");
				sql = sql.Replace ("WHERE_LABEL", "AND l.label = :label");
			} else {
				sql = sql.Replace ("JOIN_LABEL", string.Empty).Replace ("WHERE_LABEL", string.Empty);
			}

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("Units", NHibernateUtil.Decimal);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				if (label.HasValue) {
					query.SetInt32 ("label", label.Value);
				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_ProductSalesBySalesPerson", items);
		}

		public ViewResult ProductSalesBySalesPersonAndBrand ()
		{

			ViewBag.EditorField = "brand";
			ViewBag.EditorTemplate = "ProductBrandSelector";
			ViewBag.Title = Resources.ProductSalesBySalesPersonAndBrand;
			return View ("SalesPersonSummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult ProductSalesBySalesPersonAndBrand (int employee, string brand, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name,
							SUM(quantity) Units,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN product p ON d.product = p.product_id
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end WHERE_BRAND
						GROUP BY d.product";

			if (string.IsNullOrWhiteSpace (brand)) {
				sql = sql.Replace ("WHERE_BRAND", string.Empty);
			} else {
				sql = sql.Replace ("WHERE_BRAND", "AND p.brand = :brand");
			}

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("Units", NHibernateUtil.Decimal);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				if (!string.IsNullOrWhiteSpace (brand)) {
					query.SetString ("brand", brand);
				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_ProductSalesBySalesPerson", items);
		}

		public ViewResult ProductSalesBySalesPersonAndModel ()
		{

			ViewBag.EditorField = "productModel";
			ViewBag.EditorTemplate = "ProductModelSelector";
			ViewBag.Title = Resources.ProductSalesBySalesPersonAndModel;
			return View ("SalesPersonSummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult ProductSalesBySalesPersonAndModel (int employee, string productModel, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT p.brand Brand, p.model Model, p.code Code, p.name Name,
							SUM(quantity) Units,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN product p ON d.product = p.product_id
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end WHERE_MODEL
						GROUP BY d.product";

			if (string.IsNullOrWhiteSpace (productModel)) {
				sql = sql.Replace ("WHERE_MODEL", string.Empty);
			} else {
				sql = sql.Replace ("WHERE_MODEL", "AND p.model = :model");
			}

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("Brand", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Name", NHibernateUtil.String);
				query.AddScalar ("Units", NHibernateUtil.Decimal);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				if (!string.IsNullOrWhiteSpace (productModel)) {
					query.SetString ("model", productModel);
				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_ProductSalesBySalesPerson", items);
		}

		public ViewResult SalesPersonOrdersAndRefunds ()
		{

			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.SalesPersonOrdersAndRefunds;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult SalesPersonOrdersAndRefunds (int employee, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT sales_order SalesOrder, 0 Refund, date Date, name Customer,
							GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
								FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
								WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail_id) SEPARATOR ' ') Invoices,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN customer c ON m.customer = c.customer_id
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
						GROUP BY sales_order";

			var orders = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Refund", NHibernateUtil.Int32);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			sql = @"SELECT sales_order SalesOrder, customer_refund Refund, s.date Date, name Customer,
						GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
							FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
							WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail) SEPARATOR ' ') Invoices,
						-SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
						-SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
					FROM customer_refund m
					INNER JOIN sales_order s ON m.sales_order = s.sales_order_id
					INNER JOIN customer_refund_detail d ON m.customer_refund_id = d.customer_refund
					INNER JOIN customer c ON m.customer = c.customer_id
					WHERE m.sales_person = :employee AND m.completed = 1 AND m.cancelled = 0 AND
						s.date >= :start AND s.date <= :end
					GROUP BY sales_order";

			var refunds = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Refund", NHibernateUtil.Int32);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			var items = orders.ToList ();

			items.AddRange (refunds);

			return PartialView ("_SalesPersonOrdersAndRefunds", items);
		}

		public ViewResult ProductsBySupplier ()
		{

			ViewBag.EditorField = "supplier";
			ViewBag.EditorTemplate = "SupplierSelector";
			ViewBag.Title = Resources.ProductsBySupplier;
			return View ();
		}

		[HttpPost]
		public ActionResult ProductsBySupplier (string supplier)
		{

			String sql = @" SELECT 	s.supplier_id SupplierId, s.code SupplierCode, 
                            s.name SupplierName, s.comment SupplierComment, 
		                    p.name ProductName, p.product_id ProductId, p.code ProductCode 
                            FROM supplier s INNER JOIN product p ON s.supplier_id = p.supplier ";

			if (!String.IsNullOrEmpty (supplier)) {
				sql += " WHERE s.supplier_id = :id ";

			}

			sql += " order by s.supplier_id, p.product_id desc;";

			var items = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SupplierId", NHibernateUtil.Int32);
				query.AddScalar ("SupplierCode", NHibernateUtil.String);
				query.AddScalar ("SupplierName", NHibernateUtil.String);
				query.AddScalar ("SupplierComment", NHibernateUtil.String);

				query.AddScalar ("ProductId", NHibernateUtil.Int32);
				query.AddScalar ("ProductCode", NHibernateUtil.String);
				query.AddScalar ("ProductName", NHibernateUtil.String);

				if (!String.IsNullOrEmpty (supplier)) {
					query.SetInt32 ("id", Int32.Parse (supplier));

				}

				return query.DynamicList ();
			}, null);

			return PartialView ("_ProductsBySupplierReport", items);
		}

		public ViewResult ProductsOrderAndRefundsBySalesPerson ()
		{

			ViewBag.EditorField = "employee";
			ViewBag.EditorTemplate = "EmployeeSelector";
			ViewBag.Title = Resources.ProductsOrdersAndRefundsBySalesPerson;
			return View ("SummaryReport", new DateRange ());
		}

		[HttpPost]
		public ActionResult ProductsOrderAndRefundsBySalesPerson (int employee, DateRange dates)
		{

			var start = dates.StartDate;
			var end = dates.EndDate;
			string sql = @"SELECT sales_order SalesOrder, 0 Refund, date Date, c.name Customer, product_name Product, 
                            d.quantity Quantity, product_code Code, model Model,
							GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
								FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
								WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail_id) SEPARATOR ' ') Invoices,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
							SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount_rate) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
						FROM sales_order m
						INNER JOIN sales_order_detail d ON m.sales_order_id = d.sales_order
						INNER JOIN customer c ON m.customer = c.customer_id
                        INNER JOIN product p ON p.product_id = d.product
						WHERE m.salesperson = :employee AND m.completed = 1 AND m.cancelled = 0 AND
							m.date >= :start AND m.date <= :end
                            GROUP BY sales_order_detail_id";


			var orders = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Product", NHibernateUtil.String);
				query.AddScalar ("Quantity", NHibernateUtil.Decimal);
				query.AddScalar ("Refund", NHibernateUtil.Int32);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			sql = @"SELECT sales_order SalesOrder, customer_refund Refund, s.date Date, c.name Customer, product_name Product, 
				d.quantity Quantity, product_code Code, model Model,
						GROUP_CONCAT(DISTINCT (SELECT GROUP_CONCAT(DISTINCT f.batch, f.serial SEPARATOR ' ')
						FROM fiscal_document_detail fd LEFT JOIN fiscal_document f ON fd.document = f.fiscal_document_id
						WHERE f.cancelled = 0 AND fd.order_detail = d.sales_order_detail) SEPARATOR ' ') Invoices,
					-SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount) / IF(d.tax_included = 0, 1, IF(d.tax_rate > 0, 1 + d.tax_rate, 1)), 2)) Subtotal,
					-SUM(ROUND(d.quantity * d.price * d.exchange_rate * (1 - d.discount) * IF(d.tax_included = 0, IF(d.tax_rate > 0, 1 + d.tax_rate, 1), 1), 2)) Total
					FROM customer_refund m
					INNER JOIN sales_order s ON m.sales_order = s.sales_order_id
					INNER JOIN customer_refund_detail d ON m.customer_refund_id = d.customer_refund
					INNER JOIN customer c ON m.customer = c.customer_id
					INNER JOIN product p ON p.product_id = d.product
					WHERE m.sales_person = :employee AND m.completed = 1 AND m.cancelled = 0 AND
						s.date >= :start AND s.date <= :end
                            GROUP BY customer_refund_detail_id";

			var refunds = (IList<dynamic>) ActiveRecordMediator<Product>.Execute (delegate (ISession session, object instance) {
				var query = session.CreateSQLQuery (sql);

				query.AddScalar ("SalesOrder", NHibernateUtil.Int32);
				query.AddScalar ("Quantity", NHibernateUtil.Int32);
				query.AddScalar ("Product", NHibernateUtil.String);
				query.AddScalar ("Refund", NHibernateUtil.Int32);
				query.AddScalar ("Code", NHibernateUtil.String);
				query.AddScalar ("Model", NHibernateUtil.String);
				query.AddScalar ("Date", NHibernateUtil.DateTime);
				query.AddScalar ("Customer", NHibernateUtil.String);
				query.AddScalar ("Invoices", NHibernateUtil.String);
				query.AddScalar ("Subtotal", NHibernateUtil.Decimal);
				query.AddScalar ("Total", NHibernateUtil.Decimal);

				query.SetDateTime ("start", start);
				query.SetDateTime ("end", end);
				query.SetInt32 ("employee", employee);

				return query.DynamicList ();
			}, null);

			var items = orders.ToList ();

			items.AddRange (refunds.ToList ());

			return PartialView ("_ProductsOrderAndRefundsBySalesPerson", items);
		}

		public ViewResult PrintReceivedPayments (int store, DateTime start, DateTime end)
		{

			var qry = SalesOrderPayment.Queryable.Where (x => x.SalesOrder.IsPaid && x.Payment.Date > start.Date
										 && x.Payment.Date < end.Date.AddDays (1).AddMilliseconds (-1)
										 && x.Amount > 0 && x.SalesOrder.Store.Id == store)
							.Select (y => new ReceivedPayment {
								Date = y.Payment.Date,
								Customer = y.Payment.Customer,
								Amount = y.Amount,
								Method = y.Payment.Method,
								Serial = y.Payment.Serial,
								//SalesOrder = y.SalesOrder.Id
								//SalesOrders = y
							}).ToList ();

			return View ("_PdfReceivedPayments", qry);
		}

		public ViewResult ReceivedPayments ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			return View (new ReceivedPaymentsFilter { StartDate = DateTime.Now, EndDate = DateTime.Now });
		}

		[HttpPost]
		public ActionResult ReceivedPayments (ReceivedPaymentsFilter filter)
		{
			var received_payments = CustomerPayment.Queryable.Where (x => x.Date >= filter.StartDate.Date
			&& x.Date <= filter.EndDate.Date.AddDays (1).AddMilliseconds (-1));

			received_payments = filter.OnlyAppliedPayments ? received_payments.Where (x => x.Allocations.Count () > 0) : received_payments;

			var privileges = GetAccessPrivilege (SystemObjects.ReceivedPaymentsAdvancedSearchFilter);

			if (privileges.AllowRead) {
				received_payments = filter.StoreId.HasValue ? received_payments.Where (x => x.Store.Id == filter.StoreId.Value) : received_payments;
			} else {
				received_payments = received_payments.Where (x => x.Store.Id == WebConfig.Store.Id);
			}

			var items = received_payments.ToList ();

			return PartialView ("_ReceivedPayments", items);
		}

		public ActionResult ReceivedPaymentsSummary ()
		{
			var dt = DateTime.Now;
			var range = new DateRange { StartDate = dt.Date.AddDays (-1), EndDate = dt.Date };
			return View (range);
		}

		[HttpPost]
		public ActionResult ReceivedPaymentsSummary (DateRange range)
		{

			var start = range.StartDate;
			var end = range.EndDate;
			ViewBag.StartDate = start;
			ViewBag.EndDate = end;

			var stores = MBEQueryable.IQStores.ToList ();
			var expenses = ExpenseVoucher.Queryable.Where (x => x.Date < end && x.Date > start && !x.IsCancelled && x.IsCompleted).ToList ();
			var sales_orders = MBEQueryable.IQSalesOrders.Where (x => x.Date < end && x.Date > start && !x.IsCancelled && x.IsCompleted).ToList ();
			var payments = CustomerPayment.Queryable.Where (x => x.Date < end && x.Date > start).ToList ();
			var cashcounts = CashSession.Queryable.Where (x => x.Start > start && x.Start < end);

			var items = new List<ReceivedPaymentsSummaryViewModel> ();

			foreach (var store in stores) {
				items.Add (new ReceivedPaymentsSummaryViewModel {
					Store = store,
					Expenses = expenses.Where (x => x.Store == store).ToList (),
					CustomerPayments = payments.Where (x => x.Store == store).ToList (),
					SalesOrders = sales_orders.Where (x => x.Store == store).ToList (),
					CashSession = cashcounts.Where (x => x.CashDrawer.Store == store).ToList ()
				});
			}

			return PartialView ("_ReceivedPaymentsSummary", items);
		}

		public ViewResult CreditAndCollection ()
		{
			if (WebConfig.Store == null) {
				return View ("InvalidStore");
			}

			return View (new DateRange { StartDate = DateTime.Now, EndDate = DateTime.Now });
		}

		[HttpPost]
		public ActionResult CreditAndCollection (DateRange dates)
		{
			var summary = new CreditAndCollectionSummary (null, dates.StartDate, dates.EndDate);
			return PartialView ("_CreditAndCollection", summary);
		}

		#region Helpers

		void AnalyzeABC (IEnumerable<SummaryItem> items)
		{
			decimal total = items.Sum (x => x.Total);
			decimal sum = 0;
			decimal pct;

			foreach (var item in items) {
				pct = sum / total;
				sum += item.Total;

				if (pct < 0m) {
					item.Category = "X";
				} else if (pct < 0.7m) {
					item.Category = "A";
				} else if (pct < 0.95m) {
					item.Category = "B";
				} else {
					item.Category = "C";
				}
			}
		}

		#endregion
	}
}
