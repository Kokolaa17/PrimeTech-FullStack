import { DailyRevenueInterface } from "./daily-revenue-interface";
import { LowStockInterface } from "./low-stock-interface";
import { TopCustomerInterface } from "./top-customer-interface";
import { TopProductInterface } from "./top-product-interface";

export interface AnalyticsInterface {
  totalRevenue: number;
  totalOrders: number;
  totalUsers: number;
  totalProductsSold: number;
  averageOrderValue: number;
  
  pendingOrders: number;
  paidOrders: number;
  shippedOrders: number;
  deliveredOrders: number;
  canceledOrders: number;
  finishedOrders: number; 
  
  topProductsBySales: TopProductInterface[];
  topProductsByRevenue: TopProductInterface[];
  topCustomersBySpend: TopCustomerInterface[];
  topCustomersByPurchases: TopCustomerInterface[];
  dailyRevenue: DailyRevenueInterface[];
  
  cardOrders: number;
  cashOrders: number;
  paypalOrders: number;
  lowStockProducts: LowStockInterface[];
}
