export interface User {
  userID: number;
  email: string;
  mobileNumber: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}

export interface Item {
  itemID: number;
  itemName: string;
  imageURL: string;
  unitPrice: number;
}

export interface CartItem extends Item {
  quantity: number;
}

export interface OrderItemDetail {
  itemID: number;
  itemName: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}

export interface Order {
  orderID: number;
  orderRefNumber: string;
  orderTotalAmount: number;
  gstAmount: number;
  payableAmount: number;
  orderDate: string;
  status: string;
  items?: OrderItemDetail[];
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}